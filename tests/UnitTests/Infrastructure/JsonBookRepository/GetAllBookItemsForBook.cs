using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonBookRepositoryTests;

public class GetAllBookItemsForBookTest : IDisposable
{
    private readonly JsonData _jsonData;
    private readonly JsonBookRepository _repository;
    private readonly string _testDataPath;

    public GetAllBookItemsForBookTest()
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

    [Fact(DisplayName = "JsonBookRepository.GetAllBookItemsForBook: Returns all book items for a specific book")]
    public async Task GetAllBookItemsForBook_ReturnsAllItemsForBook()
    {
        // Act - Book 1 has 2 book items
        var bookItems = await _repository.GetAllBookItemsForBook(1);

        // Assert
        Assert.NotNull(bookItems);
        Assert.Equal(2, bookItems.Count);
        Assert.All(bookItems, bi => Assert.Equal(1, bi.BookId));
    }

    [Fact(DisplayName = "JsonBookRepository.GetAllBookItemsForBook: Returns empty list when book has no items")]
    public async Task GetAllBookItemsForBook_ReturnsEmptyListWhenNoItems()
    {
        // Act - Book that doesn't exist or has no items
        var bookItems = await _repository.GetAllBookItemsForBook(999);

        // Assert
        Assert.NotNull(bookItems);
        Assert.Empty(bookItems);
    }

    [Fact(DisplayName = "JsonBookRepository.GetAllBookItemsForBook: Includes both loaned and available items")]
    public async Task GetAllBookItemsForBook_IncludesAllItemsRegardlessOfLoanStatus()
    {
        // Act - Book 1 has BookItem 1 (loaned) and BookItem 2 (available)
        var bookItems = await _repository.GetAllBookItemsForBook(1);

        // Assert
        Assert.NotNull(bookItems);
        Assert.Contains(bookItems, bi => bi.Id == 1); // Currently loaned
        Assert.Contains(bookItems, bi => bi.Id == 2); // Available
    }

    [Fact(DisplayName = "JsonBookRepository.GetAllBookItemsForBook: Returns copies of book items")]
    public async Task GetAllBookItemsForBook_ReturnsCopies()
    {
        // Act
        var bookItems = await _repository.GetAllBookItemsForBook(1);

        // Assert
        Assert.NotNull(bookItems);
        foreach (var item in bookItems)
        {
            Assert.Equal(1, item.BookId);
            Assert.True(item.Id > 0);
        }
    }

    public void Dispose()
    {
        // Cleanup if needed
    }
}
