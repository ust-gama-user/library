using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonBookRepositoryTests;

public class EdgeCasesTest : IDisposable
{
    private readonly string _testDataPath;
    private readonly List<string> _tempFiles = new List<string>();

    public EdgeCasesTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Handles empty search string")]
    public async Task SearchBooks_HandlesEmptySearchString()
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
        var repository = new JsonBookRepository(jsonData);

        // Act
        var results = await repository.SearchBooks("");

        // Assert - Empty string should match all books
        Assert.NotNull(results);
        Assert.NotEmpty(results);
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Handles whitespace-only search")]
    public async Task SearchBooks_HandlesWhitespaceSearch()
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
        var repository = new JsonBookRepository(jsonData);

        // Act
        var results = await repository.SearchBooks("   ");

        // Assert
        Assert.NotNull(results);
        // Should match books that contain spaces in their titles
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Handles special characters in search")]
    public async Task SearchBooks_HandlesSpecialCharacters()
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
        var repository = new JsonBookRepository(jsonData);

        // Act - Search with apostrophe
        var results = await repository.SearchBooks("'");

        // Assert
        Assert.NotNull(results);
        // Should find books with apostrophes in titles
    }

    [Fact(DisplayName = "JsonBookRepository.GetBook: Returns null for zero ID")]
    public async Task GetBook_ReturnsNullForZeroId()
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
        var repository = new JsonBookRepository(jsonData);

        // Act
        var book = await repository.GetBook(0);

        // Assert
        Assert.Null(book);
    }

    [Fact(DisplayName = "JsonBookRepository.GetBook: Returns null for negative ID")]
    public async Task GetBook_ReturnsNullForNegativeId()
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
        var repository = new JsonBookRepository(jsonData);

        // Act
        var book = await repository.GetBook(-1);

        // Assert
        Assert.Null(book);
    }

    [Fact(DisplayName = "JsonBookRepository.GetAllBookItemsForBook: Returns empty list for invalid book ID")]
    public async Task GetAllBookItemsForBook_ReturnsEmptyForInvalidId()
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
        var repository = new JsonBookRepository(jsonData);

        // Act
        var bookItems = await repository.GetAllBookItemsForBook(-1);

        // Assert
        Assert.NotNull(bookItems);
        Assert.Empty(bookItems);
    }

    public void Dispose()
    {
        // Cleanup temp files if any
        foreach (var file in _tempFiles)
        {
            if (File.Exists(file))
            {
                File.Delete(file);
            }
        }
    }
}
