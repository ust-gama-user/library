using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class EdgeCasesTest : IDisposable
{
    private readonly string _testDataPath;

    public EdgeCasesTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null for zero ID")]
    public async Task GetLoan_ReturnsNullForZeroId()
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
        var repository = new JsonLoanRepository(jsonData);

        // Act
        var loan = await repository.GetLoan(0);

        // Assert
        Assert.Null(loan);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null for negative ID")]
    public async Task GetLoan_ReturnsNullForNegativeId()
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
        var repository = new JsonLoanRepository(jsonData);

        // Act
        var loan = await repository.GetLoan(-1);

        // Assert
        Assert.Null(loan);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetActiveLoanForBookItem: Returns null for zero book item ID")]
    public async Task GetActiveLoanForBookItem_ReturnsNullForZeroId()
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
        var repository = new JsonLoanRepository(jsonData);

        // Act
        var loan = await repository.GetActiveLoanForBookItem(0);

        // Assert
        Assert.Null(loan);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetActiveLoanForBookItem: Returns null for negative book item ID")]
    public async Task GetActiveLoanForBookItem_ReturnsNullForNegativeId()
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
        var repository = new JsonLoanRepository(jsonData);

        // Act
        var loan = await repository.GetActiveLoanForBookItem(-1);

        // Assert
        Assert.Null(loan);
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
