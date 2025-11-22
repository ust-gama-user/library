using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class GetActiveLoanForBookItemTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly JsonLoanRepository _repository;
    private readonly string _testDataPath;

    public GetActiveLoanForBookItemTest()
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

    [Fact(DisplayName = "JsonLoanRepository.GetActiveLoanForBookItem: Returns active loan when book item is loaned")]
    public async Task GetActiveLoanForBookItem_ReturnsActiveLoan()
    {
        // Act - BookItem 1 has an active loan (Loan 1 with no return date)
        var loan = await _repository.GetActiveLoanForBookItem(1);

        // Assert
        Assert.NotNull(loan);
        Assert.Equal(1, loan.BookItemId);
        Assert.Null(loan.ReturnDate);
        Assert.NotNull(loan.BookItem);
        Assert.NotNull(loan.Patron);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetActiveLoanForBookItem: Returns null when book item has no active loan")]
    public async Task GetActiveLoanForBookItem_ReturnsNullWhenNoActiveLoan()
    {
        // Act - BookItem 3 has a returned loan (Loan 2 with return date)
        var loan = await _repository.GetActiveLoanForBookItem(3);

        // Assert
        Assert.Null(loan);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetActiveLoanForBookItem: Returns null when book item has never been loaned")]
    public async Task GetActiveLoanForBookItem_ReturnsNullWhenNeverLoaned()
    {
        // Act - BookItem 2 has never been loaned
        var loan = await _repository.GetActiveLoanForBookItem(2);

        // Assert
        Assert.Null(loan);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetActiveLoanForBookItem: Returns populated loan with all related data")]
    public async Task GetActiveLoanForBookItem_ReturnsPopulatedLoan()
    {
        // Act
        var loan = await _repository.GetActiveLoanForBookItem(1);

        // Assert
        Assert.NotNull(loan);
        Assert.NotNull(loan.BookItem);
        Assert.NotNull(loan.BookItem.Book);
        Assert.NotNull(loan.BookItem.Book.Author);
        Assert.NotNull(loan.Patron);
        Assert.Equal("Harry Potter and the Philosopher's Stone", loan.BookItem.Book.Title);
        Assert.Equal("John Doe", loan.Patron.Name);
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
