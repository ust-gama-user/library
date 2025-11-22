using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonBookRepositoryTests;

public class SearchBooksTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly JsonBookRepository _repository;
    private readonly string _testDataPath;

    public SearchBooksTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
        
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

        _jsonData = new JsonData(configuration);
        _repository = new JsonBookRepository(_jsonData);
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Returns books matching search input")]
    public async Task SearchBooks_ReturnsMatchingBooks()
    {
        // Act
        var results = await _repository.SearchBooks("Harry");

        // Assert
        Assert.NotEmpty(results);
        Assert.Single(results);
        Assert.Equal("Harry Potter and the Philosopher's Stone", results[0].Title);
        Assert.NotNull(results[0].Author);
        Assert.Equal("J.K. Rowling", results[0].Author.Name);
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Returns multiple books when search matches multiple titles")]
    public async Task SearchBooks_ReturnsMultipleMatches()
    {
        // Act
        var results = await _repository.SearchBooks("Pride");

        // Assert
        Assert.NotEmpty(results);
        Assert.Contains(results, b => b.Title.Contains("Pride"));
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Returns empty list when no books match")]
    public async Task SearchBooks_ReturnsEmptyListWhenNoMatch()
    {
        // Act
        var results = await _repository.SearchBooks("NonexistentBook");

        // Assert
        Assert.Empty(results);
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Search is case insensitive")]
    public async Task SearchBooks_IsCaseInsensitive()
    {
        // Act
        var results = await _repository.SearchBooks("HARRY");

        // Assert
        Assert.NotEmpty(results);
        Assert.Single(results);
    }

    [Fact(DisplayName = "JsonBookRepository.SearchBooks: Returns sorted results")]
    public async Task SearchBooks_ReturnsSortedResults()
    {
        // Act - Search for empty string to get all books
        var results = await _repository.SearchBooks("");

        // Assert
        Assert.True(results.Count >= 2);
        for (int i = 1; i < results.Count; i++)
        {
            Assert.True(String.Compare(results[i - 1].Title, results[i].Title) <= 0);
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
