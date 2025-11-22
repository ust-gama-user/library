using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonDataTests;

public class PopulationMethodsTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly string _testDataPath;

    public PopulationMethodsTest()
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
        _jsonData.LoadData().Wait();
    }

    [Fact(DisplayName = "JsonData.GetPopulatedBook: Populates book with author and available book items")]
    public void GetPopulatedBook_PopulatesBookCorrectly()
    {
        // Arrange
        var book = _jsonData.Books!.First(b => b.Id == 1);

        // Act
        var populated = _jsonData.GetPopulatedBook(book);

        // Assert
        Assert.NotNull(populated);
        Assert.NotNull(populated.Author);
        Assert.Equal("J.K. Rowling", populated.Author.Name);
        Assert.NotNull(populated.BookItems);
        // BookItem 1 is loaned (should be excluded), BookItem 2 is available (should be included)
        Assert.DoesNotContain(populated.BookItems, bi => bi.Id == 1);
        Assert.Contains(populated.BookItems, bi => bi.Id == 2);
    }

    [Fact(DisplayName = "JsonData.GetPopulatedBooks: Populates multiple books")]
    public void GetPopulatedBooks_PopulatesMultipleBooks()
    {
        // Arrange
        var books = _jsonData.Books!.Take(2);

        // Act
        var populated = _jsonData.GetPopulatedBooks(books);

        // Assert
        Assert.NotNull(populated);
        Assert.Equal(2, populated.Count);
        Assert.All(populated, b => Assert.NotNull(b.Author));
    }

    [Fact(DisplayName = "JsonData.GetPopulatedPatron: Populates patron with loans")]
    public void GetPopulatedPatron_PopulatesPatronWithLoans()
    {
        // Arrange
        var patron = _jsonData.Patrons!.First(p => p.Id == 1);

        // Act
        var populated = _jsonData.GetPopulatedPatron(patron);

        // Assert
        Assert.NotNull(populated);
        Assert.Equal("John Doe", populated.Name);
        Assert.NotNull(populated.Loans);
        Assert.NotEmpty(populated.Loans);
        
        var loan = populated.Loans.First();
        Assert.NotNull(loan.BookItem);
        Assert.NotNull(loan.BookItem.Book);
    }

    [Fact(DisplayName = "JsonData.GetPopulatedPatrons: Populates multiple patrons")]
    public void GetPopulatedPatrons_PopulatesMultiplePatrons()
    {
        // Arrange
        var patrons = _jsonData.Patrons!;

        // Act
        var populated = _jsonData.GetPopulatedPatrons(patrons);

        // Assert
        Assert.NotNull(populated);
        Assert.Equal(patrons.Count, populated.Count);
        Assert.All(populated, p => Assert.NotNull(p.Loans));
    }

    [Fact(DisplayName = "JsonData.GetPopulatedLoan: Populates loan with book item and patron")]
    public void GetPopulatedLoan_PopulatesLoanCorrectly()
    {
        // Arrange
        var loan = _jsonData.Loans!.First(l => l.Id == 1);

        // Act
        var populated = _jsonData.GetPopulatedLoan(loan);

        // Assert
        Assert.NotNull(populated);
        Assert.NotNull(populated.BookItem);
        Assert.NotNull(populated.BookItem.Book);
        Assert.NotNull(populated.BookItem.Book.Author);
        Assert.NotNull(populated.Patron);
        Assert.Equal("John Doe", populated.Patron.Name);
        Assert.Equal("Harry Potter and the Philosopher's Stone", populated.BookItem.Book.Title);
    }

    [Fact(DisplayName = "JsonData.GetPopulatedBookItem: Populates book item with book and author")]
    public void GetPopulatedBookItem_PopulatesBookItemCorrectly()
    {
        // Arrange
        var bookItem = _jsonData.BookItems!.First(bi => bi.Id == 1);

        // Act
        var populated = _jsonData.GetPopulatedBookItem(bookItem);

        // Assert
        Assert.NotNull(populated);
        Assert.NotNull(populated.Book);
        Assert.Equal("Harry Potter and the Philosopher's Stone", populated.Book.Title);
        Assert.NotNull(populated.Book.Author);
        Assert.Equal("J.K. Rowling", populated.Book.Author.Name);
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
