using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class GetLoanTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly JsonLoanRepository _repository;
    private readonly string _testDataPath;

    public GetLoanTest()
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
        _repository = new JsonLoanRepository(_jsonData);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns populated loan when found")]
    public async Task GetLoan_ReturnsPopulatedLoan()
    {
        // Act
        var loan = await _repository.GetLoan(1);

        // Assert
        Assert.NotNull(loan);
        Assert.Equal(1, loan.Id);
        Assert.Equal(1, loan.BookItemId);
        Assert.Equal(1, loan.PatronId);
        Assert.NotNull(loan.BookItem);
        Assert.NotNull(loan.Patron);
        Assert.Equal("John Doe", loan.Patron.Name);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null when loan not found")]
    public async Task GetLoan_ReturnsNullWhenNotFound()
    {
        // Act
        var loan = await _repository.GetLoan(999);

        // Assert
        Assert.Null(loan);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Populates BookItem with Book and Author")]
    public async Task GetLoan_PopulatesBookItemWithBookAndAuthor()
    {
        // Act
        var loan = await _repository.GetLoan(1);

        // Assert
        Assert.NotNull(loan);
        Assert.NotNull(loan.BookItem);
        Assert.NotNull(loan.BookItem.Book);
        Assert.Equal("Harry Potter and the Philosopher's Stone", loan.BookItem.Book.Title);
        Assert.NotNull(loan.BookItem.Book.Author);
        Assert.Equal("J.K. Rowling", loan.BookItem.Book.Author.Name);
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
