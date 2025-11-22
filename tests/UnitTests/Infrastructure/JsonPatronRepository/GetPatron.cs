using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonPatronRepositoryTests;

public class GetPatronTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly JsonPatronRepository _repository;
    private readonly string _testDataPath;

    public GetPatronTest()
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

    [Fact(DisplayName = "JsonPatronRepository.GetPatron: Returns populated patron when found")]
    public async Task GetPatron_ReturnsPopulatedPatron()
    {
        // Act
        var patron = await _repository.GetPatron(1);

        // Assert
        Assert.NotNull(patron);
        Assert.Equal("John Doe", patron.Name);
        Assert.NotNull(patron.Loans);
        Assert.NotEmpty(patron.Loans);
    }

    [Fact(DisplayName = "JsonPatronRepository.GetPatron: Returns null when patron not found")]
    public async Task GetPatron_ReturnsNullWhenNotFound()
    {
        // Act
        var patron = await _repository.GetPatron(999);

        // Assert
        Assert.Null(patron);
    }

    [Fact(DisplayName = "JsonPatronRepository.GetPatron: Populates patron loans with book details")]
    public async Task GetPatron_PopulatesLoansWithBookDetails()
    {
        // Act
        var patron = await _repository.GetPatron(1);

        // Assert
        Assert.NotNull(patron);
        Assert.NotNull(patron.Loans);
        Assert.NotEmpty(patron.Loans);
        
        var loan = patron.Loans.First();
        Assert.NotNull(loan.BookItem);
        Assert.NotNull(loan.BookItem.Book);
        Assert.NotNull(loan.BookItem.Book.Author);
        Assert.Equal("Harry Potter and the Philosopher's Stone", loan.BookItem.Book.Title);
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
