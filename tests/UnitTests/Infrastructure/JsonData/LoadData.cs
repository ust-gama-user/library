using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonDataTests;

public class LoadDataTest : IDisposable
{
    private readonly string _testDataPath;

    public LoadDataTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
    }

    [Fact(DisplayName = "JsonData.LoadData: Loads all data from JSON files")]
    public async Task LoadData_LoadsAllData()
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

        // Act
        await jsonData.LoadData();

        // Assert
        Assert.NotNull(jsonData.Authors);
        Assert.NotNull(jsonData.Books);
        Assert.NotNull(jsonData.BookItems);
        Assert.NotNull(jsonData.Patrons);
        Assert.NotNull(jsonData.Loans);

        Assert.NotEmpty(jsonData.Authors);
        Assert.NotEmpty(jsonData.Books);
        Assert.NotEmpty(jsonData.BookItems);
        Assert.NotEmpty(jsonData.Patrons);
        Assert.NotEmpty(jsonData.Loans);
    }

    [Fact(DisplayName = "JsonData.EnsureDataLoaded: Loads data only once")]
    public async Task EnsureDataLoaded_LoadsDataOnlyOnce()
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

        // Act
        await jsonData.EnsureDataLoaded();
        var firstPatronRef = jsonData.Patrons;
        
        await jsonData.EnsureDataLoaded();
        var secondPatronRef = jsonData.Patrons;

        // Assert
        Assert.Same(firstPatronRef, secondPatronRef);
    }

    [Fact(DisplayName = "JsonData.EnsureDataLoaded: Loads data when not previously loaded")]
    public async Task EnsureDataLoaded_LoadsDataWhenNull()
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

        // Act
        await jsonData.EnsureDataLoaded();

        // Assert
        Assert.NotNull(jsonData.Patrons);
        Assert.NotEmpty(jsonData.Patrons);
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
