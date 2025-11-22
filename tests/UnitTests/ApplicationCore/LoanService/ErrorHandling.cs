using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.ApplicationCore.Enums;

namespace Library.UnitTests.ApplicationCore.LoanServiceTests;

public class ErrorHandlingTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly LoanService _loanService;

    public ErrorHandlingTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();
        _loanService = new LoanService(_mockLoanRepository);
    }

    [Fact(DisplayName = "LoanService.ExtendLoan: Returns Error when repository throws exception")]
    public async Task ExtendLoan_ReturnsErrorWhenRepositoryThrows()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanId = loan.Id;
        
        _mockLoanRepository.GetLoan(loanId).Returns(loan);
        _mockLoanRepository.UpdateLoan(Arg.Any<Loan>()).Throws(new Exception("Database error"));

        // Act
        LoanExtensionStatus extensionStatus = await _loanService.ExtendLoan(loanId);

        // Assert
        Assert.Equal(LoanExtensionStatus.Error, extensionStatus);
    }

    [Fact(DisplayName = "LoanService.ReturnLoan: Returns Error when repository throws exception")]
    public async Task ReturnLoan_ReturnsErrorWhenRepositoryThrows()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanId = loan.Id;
        
        _mockLoanRepository.GetLoan(loanId).Returns(loan);
        _mockLoanRepository.UpdateLoan(Arg.Any<Loan>()).Throws(new Exception("Database error"));

        // Act
        LoanReturnStatus returnStatus = await _loanService.ReturnLoan(loanId);

        // Assert
        Assert.Equal(LoanReturnStatus.Error, returnStatus);
    }

    [Fact(DisplayName = "LoanService.ExtendLoan: Returns Error when repository throws InvalidOperationException")]
    public async Task ExtendLoan_ReturnsErrorWhenInvalidOperationException()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanId = loan.Id;
        
        _mockLoanRepository.GetLoan(loanId).Returns(loan);
        _mockLoanRepository.UpdateLoan(Arg.Any<Loan>()).Throws(new InvalidOperationException("Invalid operation"));

        // Act
        LoanExtensionStatus extensionStatus = await _loanService.ExtendLoan(loanId);

        // Assert
        Assert.Equal(LoanExtensionStatus.Error, extensionStatus);
    }

    [Fact(DisplayName = "LoanService.ReturnLoan: Returns Error when repository throws IOException")]
    public async Task ReturnLoan_ReturnsErrorWhenIOException()
    {
        // Arrange
        var patron = PatronFactory.CreateCurrentPatron();
        var loan = LoanFactory.CreateCurrentLoanForPatron(patron);
        var loanId = loan.Id;
        
        _mockLoanRepository.GetLoan(loanId).Returns(loan);
        _mockLoanRepository.UpdateLoan(Arg.Any<Loan>()).Throws(new System.IO.IOException("File error"));

        // Act
        LoanReturnStatus returnStatus = await _loanService.ReturnLoan(loanId);

        // Assert
        Assert.Equal(LoanReturnStatus.Error, returnStatus);
    }
}
