using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonBookRepositoryTests;

public class GetBookTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly JsonBookRepository _repository;
    private readonly string _testDataPath;

    public GetBookTest()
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

    [Fact(DisplayName = "JsonBookRepository.GetBook: Returns populated book when found")]
    public async Task GetBook_ReturnsPopulatedBook()
    {
        // Act
        var book = await _repository.GetBook(1);

        // Assert
        Assert.NotNull(book);
        Assert.Equal("Harry Potter and the Philosopher's Stone", book.Title);
        Assert.NotNull(book.Author);
        Assert.Equal("J.K. Rowling", book.Author.Name);
        Assert.NotNull(book.BookItems);
    }

    [Fact(DisplayName = "JsonBookRepository.GetBook: Returns null when book not found")]
    public async Task GetBook_ReturnsNullWhenNotFound()
    {
        // Act
        var book = await _repository.GetBook(999);

        // Assert
        Assert.Null(book);
    }

    [Fact(DisplayName = "JsonBookRepository.GetBook: Excludes loaned book items from BookItems list")]
    public async Task GetBook_ExcludesLoanedBookItems()
    {
        // Act - Book with Id 1 has BookItem Id 1 which is currently loaned
        var book = await _repository.GetBook(1);

        // Assert
        Assert.NotNull(book);
        Assert.NotNull(book.BookItems);
        // BookItem 1 should be excluded as it's currently loaned (Loan 1 has no return date)
        Assert.DoesNotContain(book.BookItems, bi => bi.Id == 1);
        // BookItem 2 should be included as it's not loaned
        Assert.Contains(book.BookItems, bi => bi.Id == 2);
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
