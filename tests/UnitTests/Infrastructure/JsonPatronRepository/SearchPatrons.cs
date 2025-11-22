using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonPatronRepositoryTests;

public class SearchPatronsTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly JsonPatronRepository _repository;
    private readonly string _testDataPath;

    public SearchPatronsTest()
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
        _repository = new JsonPatronRepository(_jsonData);
    }

    [Fact(DisplayName = "JsonPatronRepository.SearchPatrons: Returns patrons matching search input")]
    public async Task SearchPatrons_ReturnsMatchingPatrons()
    {
        // Act
        var results = await _repository.SearchPatrons("John");

        // Assert
        Assert.NotEmpty(results);
        Assert.Single(results);
        Assert.Equal("John Doe", results[0].Name);
    }

    [Fact(DisplayName = "JsonPatronRepository.SearchPatrons: Returns empty list when no patrons match")]
    public async Task SearchPatrons_ReturnsEmptyListWhenNoMatch()
    {
        // Act
        var results = await _repository.SearchPatrons("NonexistentPatron");

        // Assert
        Assert.Empty(results);
    }

    [Fact(DisplayName = "JsonPatronRepository.SearchPatrons: Returns sorted results")]
    public async Task SearchPatrons_ReturnsSortedResults()
    {
        // Act - Search for empty string to get all patrons
        var results = await _repository.SearchPatrons("");

        // Assert
        Assert.True(results.Count >= 2);
        for (int i = 1; i < results.Count; i++)
        {
            Assert.True(String.Compare(results[i - 1].Name, results[i].Name) <= 0);
        }
    }

    [Fact(DisplayName = "JsonPatronRepository.SearchPatrons: Returns populated patrons with loans")]
    public async Task SearchPatrons_ReturnsPopulatedPatrons()
    {
        // Act
        var results = await _repository.SearchPatrons("John");

        // Assert
        Assert.NotEmpty(results);
        var patron = results[0];
        Assert.NotNull(patron.Loans);
        Assert.NotEmpty(patron.Loans); // John has an active loan
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
