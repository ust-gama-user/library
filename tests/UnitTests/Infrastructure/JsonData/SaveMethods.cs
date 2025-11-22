using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonDataTests;

public class SaveMethodsTest : IDisposable
{
    private readonly string _testDataPath;
    private string _testLoansFile;
    private string _testPatronsFile;

    public SaveMethodsTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
        _testLoansFile = Path.Combine(_testDataPath, $"Loans_SaveTest_{Guid.NewGuid()}.json");
        _testPatronsFile = Path.Combine(_testDataPath, $"Patrons_SaveTest_{Guid.NewGuid()}.json");
    }

    [Fact(DisplayName = "JsonData.SaveLoans: Saves loans to file")]
    public async Task SaveLoans_SavesLoansToFile()
    {
        // Arrange
        File.Copy(Path.Combine(_testDataPath, "Loans.json"), _testLoansFile, true);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(_testDataPath, "Patrons.json"),
                ["JsonPaths:Loans"] = _testLoansFile
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        var loans = jsonData.Loans!.ToList();
        var newLoan = new Loan
        {
            Id = 3,
            BookItemId = 4,
            PatronId = 1,
            LoanDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            ReturnDate = null
        };
        loans.Add(newLoan);

        // Act
        await jsonData.SaveLoans(loans);
        
        // Reload to verify
        await jsonData.LoadData();

        // Assert
        Assert.NotNull(jsonData.Loans);
        Assert.Contains(jsonData.Loans, l => l.Id == 3);
    }

    [Fact(DisplayName = "JsonData.SaveLoans: Saves only core loan properties")]
    public async Task SaveLoans_SavesOnlyLoanProperties()
    {
        // Arrange
        File.Copy(Path.Combine(_testDataPath, "Loans.json"), _testLoansFile, true);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(_testDataPath, "Patrons.json"),
                ["JsonPaths:Loans"] = _testLoansFile
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        var loan = jsonData.Loans!.First();
        var populatedLoan = jsonData.GetPopulatedLoan(loan);
        
        // Act
        await jsonData.SaveLoans(new[] { populatedLoan });
        
        // Reload to verify core properties are saved
        await jsonData.LoadData();

        // Assert - Core loan properties should be preserved
        var savedLoan = jsonData.Loans!.First(l => l.Id == loan.Id);
        Assert.Equal(loan.BookItemId, savedLoan.BookItemId);
        Assert.Equal(loan.PatronId, savedLoan.PatronId);
        Assert.Equal(loan.LoanDate, savedLoan.LoanDate);
        Assert.Equal(loan.DueDate, savedLoan.DueDate);
    }

    [Fact(DisplayName = "JsonData.SavePatrons: Saves patrons to file")]
    public async Task SavePatrons_SavesPatronsToFile()
    {
        // Arrange
        File.Copy(Path.Combine(_testDataPath, "Patrons.json"), _testPatronsFile, true);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = _testPatronsFile,
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        var patrons = jsonData.Patrons!.ToList();
        var newPatron = new Patron
        {
            Id = 3,
            Name = "Test Patron",
            MembershipStart = DateTime.Now,
            MembershipEnd = DateTime.Now.AddYears(1),
            ImageName = "test.jpg"
        };
        patrons.Add(newPatron);

        // Act
        await jsonData.SavePatrons(patrons);
        
        // Reload to verify
        await jsonData.LoadData();

        // Assert
        Assert.NotNull(jsonData.Patrons);
        Assert.Contains(jsonData.Patrons, p => p.Id == 3);
    }

    [Fact(DisplayName = "JsonData.SavePatrons: Saves only core patron properties")]
    public async Task SavePatrons_SavesOnlyPatronProperties()
    {
        // Arrange
        File.Copy(Path.Combine(_testDataPath, "Patrons.json"), _testPatronsFile, true);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = _testPatronsFile,
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        var patron = jsonData.Patrons!.First();
        var populatedPatron = jsonData.GetPopulatedPatron(patron);
        
        // Act
        await jsonData.SavePatrons(new[] { populatedPatron });
        
        // Reload to verify core properties are saved
        await jsonData.LoadData();

        // Assert - Core patron properties should be preserved
        var savedPatron = jsonData.Patrons!.First(p => p.Id == patron.Id);
        Assert.Equal(patron.Name, savedPatron.Name);
        Assert.Equal(patron.MembershipStart, savedPatron.MembershipStart);
        Assert.Equal(patron.MembershipEnd, savedPatron.MembershipEnd);
        Assert.Equal(patron.ImageName, savedPatron.ImageName);
    }

    public void Dispose()
    {
        // Cleanup test files
        if (File.Exists(_testLoansFile))
        {
            File.Delete(_testLoansFile);
        }
        if (File.Exists(_testPatronsFile))
        {
            File.Delete(_testPatronsFile);
        }
    }
}
