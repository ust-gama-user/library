using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;

namespace Library.UnitTests.Infrastructure.JsonPatronRepositoryTests;

public class UpdatePatronTest : IDisposable
{
    private readonly string _testDataPath;
    private string _testPatronsFile;

    public UpdatePatronTest()
    {
        _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Infrastructure", "TestData");
        _testPatronsFile = Path.Combine(_testDataPath, $"Patrons_Test_{Guid.NewGuid()}.json");
    }

    [Fact(DisplayName = "JsonPatronRepository.UpdatePatron: Updates patron successfully")]
    public async Task UpdatePatron_UpdatesPatronSuccessfully()
    {
        // Arrange
        var sourceFile = Path.Combine(_testDataPath, "Patrons.json");
        File.Copy(sourceFile, _testPatronsFile, true);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = _testPatronsFile,
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        var repository = new JsonPatronRepository(jsonData);

        var patron = await repository.GetPatron(1);
        Assert.NotNull(patron);

        // Act
        patron.MembershipEnd = new DateTime(2026, 1, 1);
        await repository.UpdatePatron(patron);

        // Assert
        var updatedPatron = await repository.GetPatron(1);
        Assert.NotNull(updatedPatron);
        Assert.Equal(new DateTime(2026, 1, 1), updatedPatron.MembershipEnd);
    }

    [Fact(DisplayName = "JsonPatronRepository.UpdatePatron: Updates patron name")]
    public async Task UpdatePatron_UpdatesPatronName()
    {
        // Arrange
        var sourceFile = Path.Combine(_testDataPath, "Patrons.json");
        File.Copy(sourceFile, _testPatronsFile, true);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = _testPatronsFile,
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        var repository = new JsonPatronRepository(jsonData);

        var patron = await repository.GetPatron(1);
        Assert.NotNull(patron);

        // Act
        patron.Name = "John Smith";
        await repository.UpdatePatron(patron);

        // Assert
        var updatedPatron = await repository.GetPatron(1);
        Assert.NotNull(updatedPatron);
        Assert.Equal("John Smith", updatedPatron.Name);
    }

    [Fact(DisplayName = "JsonPatronRepository.UpdatePatron: Does not update non-existent patron")]
    public async Task UpdatePatron_DoesNotUpdateNonExistentPatron()
    {
        // Arrange
        var sourceFile = Path.Combine(_testDataPath, "Patrons.json");
        File.Copy(sourceFile, _testPatronsFile, true);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["JsonPaths:Authors"] = Path.Combine(_testDataPath, "Authors.json"),
                ["JsonPaths:Books"] = Path.Combine(_testDataPath, "Books.json"),
                ["JsonPaths:BookItems"] = Path.Combine(_testDataPath, "BookItems.json"),
                ["JsonPaths:Patrons"] = _testPatronsFile,
                ["JsonPaths:Loans"] = Path.Combine(_testDataPath, "Loans.json")
            }!)
            .Build();

        var jsonData = new JsonData(configuration);
        var repository = new JsonPatronRepository(jsonData);

        var nonExistentPatron = new Patron
        {
            Id = 999,
            Name = "Ghost Patron",
            MembershipStart = DateTime.Now,
            MembershipEnd = DateTime.Now.AddYears(1),
            ImageName = "ghost.jpg"
        };

        // Act & Assert - Should not throw
        await repository.UpdatePatron(nonExistentPatron);

        var patron = await repository.GetPatron(999);
        Assert.Null(patron);
    }

    public void Dispose()
    {
        // Cleanup test file
        if (File.Exists(_testPatronsFile))
        {
            File.Delete(_testPatronsFile);
        }
    }
}
