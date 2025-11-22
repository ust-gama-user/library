using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

namespace Library.UnitTests.ApplicationCore.PatronServiceTests;

public class ErrorHandlingTest
{
    private readonly IPatronRepository _mockPatronRepository;
    private readonly PatronService _patronService;

    public ErrorHandlingTest()
    {
        _mockPatronRepository = Substitute.For<IPatronRepository>();
        _patronService = new PatronService(_mockPatronRepository);
    }

    [Fact(DisplayName = "PatronService.RenewMembership: Returns Error when repository throws exception")]
    public async Task RenewMembership_ReturnsErrorWhenRepositoryThrows()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var patronId = patron.Id;
        
        _mockPatronRepository.GetPatron(patronId).Returns(patron);
        _mockPatronRepository.UpdatePatron(Arg.Any<Patron>()).Throws(new Exception("Database error"));

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenewMembership(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Error, renewalStatus);
    }

    [Fact(DisplayName = "PatronService.RenewMembership: Returns Error when repository throws InvalidOperationException")]
    public async Task RenewMembership_ReturnsErrorWhenInvalidOperationException()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var patronId = patron.Id;
        
        _mockPatronRepository.GetPatron(patronId).Returns(patron);
        _mockPatronRepository.UpdatePatron(Arg.Any<Patron>()).Throws(new InvalidOperationException("Invalid operation"));

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenewMembership(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Error, renewalStatus);
    }

    [Fact(DisplayName = "PatronService.RenewMembership: Returns Error when repository throws IOException")]
    public async Task RenewMembership_ReturnsErrorWhenIOException()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var patronId = patron.Id;
        
        _mockPatronRepository.GetPatron(patronId).Returns(patron);
        _mockPatronRepository.UpdatePatron(Arg.Any<Patron>()).Throws(new System.IO.IOException("File error"));

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenewMembership(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Error, renewalStatus);
    }

    [Fact(DisplayName = "PatronService.RenewMembership: Returns Error even with expired membership when repository throws")]
    public async Task RenewMembership_ReturnsErrorWithExpiredMembership()
    {
        // Arrange
        var patron = PatronFactory.CreateExpiredPatron();
        var patronId = patron.Id;
        
        _mockPatronRepository.GetPatron(patronId).Returns(patron);
        _mockPatronRepository.UpdatePatron(Arg.Any<Patron>()).Throws(new Exception("Database error"));

        // Act
        MembershipRenewalStatus renewalStatus = await _patronService.RenewMembership(patronId);

        // Assert
        Assert.Equal(MembershipRenewalStatus.Error, renewalStatus);
    }
}
