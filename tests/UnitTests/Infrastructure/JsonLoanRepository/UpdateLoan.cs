using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class UpdateLoanTest : IDisposable
{
    private readonly string _testDataPath;
    private string _testLoansFile;

    public UpdateLoanTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
        _testLoansFile = Path.Combine(_testDataPath, $"Loans_Test_{Guid.NewGuid()}.json");
    }

    [Fact(DisplayName = "JsonLoanRepository.UpdateLoan: Updates loan successfully")]
    public async Task UpdateLoan_UpdatesLoanSuccessfully()
    {
        // Arrange
        var sourceFile = Path.Combine(_testDataPath, "Loans.json");
        File.Copy(sourceFile, _testLoansFile, true);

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
        var repository = new JsonLoanRepository(jsonData);

        var loan = await repository.GetLoan(1);
        Assert.NotNull(loan);

        // Act
        loan.ReturnDate = new DateTime(2024, 11, 20);
        await repository.UpdateLoan(loan);

        // Assert
        var updatedLoan = await repository.GetLoan(1);
        Assert.NotNull(updatedLoan);
        Assert.NotNull(updatedLoan.ReturnDate);
        Assert.Equal(new DateTime(2024, 11, 20), updatedLoan.ReturnDate);
    }

    [Fact(DisplayName = "JsonLoanRepository.UpdateLoan: Does not update non-existent loan")]
    public async Task UpdateLoan_DoesNotUpdateNonExistentLoan()
    {
        // Arrange
        var sourceFile = Path.Combine(_testDataPath, "Loans.json");
        File.Copy(sourceFile, _testLoansFile, true);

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
        var repository = new JsonLoanRepository(jsonData);

        var nonExistentLoan = new Loan
        {
            Id = 999,
            BookItemId = 1,
            PatronId = 1,
            LoanDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            ReturnDate = null
        };

        // Act & Assert - Should not throw
        await repository.UpdateLoan(nonExistentLoan);

        var loan = await repository.GetLoan(999);
        Assert.Null(loan);
    }

    public void Dispose()
    {
        // Cleanup test file
        if (File.Exists(_testLoansFile))
        {
            File.Delete(_testLoansFile);
        }
    }
}
