using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonDataTests;

public class EdgeCasesTest : IDisposable
{
    private readonly string _testDataPath;
    private readonly List<string> _tempFiles = new List<string>();

    public EdgeCasesTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
    }

    [Fact(DisplayName = "JsonData.LoadData: Handles empty JSON arrays")]
    public async Task LoadData_HandlesEmptyJsonArrays()
    {
        // Arrange
        var emptyAuthorsFile = CreateTempJsonFile("[]");
        var emptyBooksFile = CreateTempJsonFile("[]");
        var emptyBookItemsFile = CreateTempJsonFile("[]");
        var emptyPatronsFile = CreateTempJsonFile("[]");
        var emptyLoansFile = CreateTempJsonFile("[]");

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = emptyAuthorsFile,
                ["JsonPaths:Books"] = emptyBooksFile,
                ["JsonPaths:BookItems"] = emptyBookItemsFile,
                ["JsonPaths:Patrons"] = emptyPatronsFile,
                ["JsonPaths:Loans"] = emptyLoansFile
            }!)
            .Build();

        var jsonData = new JsonData(configuration);

        // Act
        await jsonData.LoadData();

        // Assert
        Assert.NotNull(jsonData.Authors);
        Assert.NotNull(jsonData.Books);
        Assert.NotNull(jsonData.BookItems);
        Assert.NotNull(jsonData.Patrons);
        Assert.NotNull(jsonData.Loans);
        
        Assert.Empty(jsonData.Authors);
        Assert.Empty(jsonData.Books);
        Assert.Empty(jsonData.BookItems);
        Assert.Empty(jsonData.Patrons);
        Assert.Empty(jsonData.Loans);
    }

    [Fact(DisplayName = "JsonData.GetPopulatedBook: Handles book with no author")]
    public async Task GetPopulatedBook_HandlesBookWithNoAuthor()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(_testDataPath, "Patrons.json"),
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        var bookWithNonExistentAuthor = new Book
        {
            Id = 999,
            Title = "Orphan Book",
            AuthorId = 999, // Non-existent author
            Genre = "Mystery",
            ISBN = "000-0-0000-0000-0",
            ImageName = "orphan.jpg"
        };

        // Act
        var populated = jsonData.GetPopulatedBook(bookWithNonExistentAuthor);

        // Assert
        Assert.NotNull(populated);
        Assert.Null(populated.Author); // Author should be null if not found
    }

    [Fact(DisplayName = "JsonData.GetPopulatedPatron: Handles patron with no loans")]
    public async Task GetPopulatedPatron_HandlesPatronWithNoLoans()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(_testDataPath, "Patrons.json"),
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        var patronWithNoLoans = new Patron
        {
            Id = 999,
            Name = "New Patron",
            MembershipStart = DateTime.Now,
            MembershipEnd = DateTime.Now.AddYears(1),
            ImageName = "new.jpg"
        };

        // Act
        var populated = jsonData.GetPopulatedPatron(patronWithNoLoans);

        // Assert
        Assert.NotNull(populated);
        Assert.NotNull(populated.Loans);
        Assert.Empty(populated.Loans);
    }

    [Fact(DisplayName = "JsonData.SaveLoans: Handles empty loan list")]
    public async Task SaveLoans_HandlesEmptyLoanList()
    {
        // Arrange
        var emptyLoansFile = CreateTempJsonFile("[]");

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(_testDataPath, "Patrons.json"),
                ["JsonPaths:Loans"] = emptyLoansFile
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        // Act
        await jsonData.SaveLoans(new List<Loan>());
        await jsonData.LoadData();

        // Assert
        Assert.NotNull(jsonData.Loans);
        Assert.Empty(jsonData.Loans);
    }

    [Fact(DisplayName = "JsonData.SavePatrons: Handles empty patron list")]
    public async Task SavePatrons_HandlesEmptyPatronList()
    {
        // Arrange
        var emptyPatronsFile = CreateTempJsonFile("[]");

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = emptyPatronsFile,
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        // Act
        await jsonData.SavePatrons(new List<Patron>());
        await jsonData.LoadData();

        // Assert
        Assert.NotNull(jsonData.Patrons);
        Assert.Empty(jsonData.Patrons);
    }

    [Fact(DisplayName = "JsonData.GetPopulatedBooks: Handles empty book list")]
    public async Task GetPopulatedBooks_HandlesEmptyList()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(_testDataPath, "Patrons.json"),
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        // Act
        var populated = jsonData.GetPopulatedBooks(new List<Book>());

        // Assert
        Assert.NotNull(populated);
        Assert.Empty(populated);
    }

    [Fact(DisplayName = "JsonData.GetPopulatedPatrons: Handles empty patron list")]
    public async Task GetPopulatedPatrons_HandlesEmptyList()
    {
        // Arrange
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = Path.Combine(_testDataPath, "Patrons.json"),
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        await jsonData.LoadData();

        // Act
        var populated = jsonData.GetPopulatedPatrons(new List<Patron>());

        // Assert
        Assert.NotNull(populated);
        Assert.Empty(populated);
    }

    private string CreateTempJsonFile(string content)
    {
        var tempFile = Path.Combine(_testDataPath, $"temp_{Guid.NewGuid()}.json");
        File.WriteAllText(tempFile, content);
        _tempFiles.Add(tempFile);
        return tempFile;
    }

    public void Dispose()
    {
        // Cleanup temp files
        foreach (var file in _tempFiles)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }
        }
    }
}
