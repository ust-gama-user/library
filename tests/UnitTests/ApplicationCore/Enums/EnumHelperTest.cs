using Library.ApplicationCore.Enums;
using System.ComponentModel;

namespace Library.UnitTests.ApplicationCore.EnumsTests;

public class EnumHelperTest
{
    [Fact(DisplayName = "EnumHelper.GetDescription: Returns description for enum with DescriptionAttribute")]
    public void GetDescription_ReturnsDescriptionForEnumWithAttribute()
    {
        // Arrange
        var status = LoanExtensionStatus.Success;

        // Act
        var description = EnumHelper.GetDescription(status);

        // Assert
        Assert.Equal("Book loan extension was successful.", description);
    }

    [Fact(DisplayName = "EnumHelper.GetDescription: Returns enum name when no DescriptionAttribute exists")]
    public void GetDescription_ReturnsEnumNameWhenNoAttribute()
    {
        // Arrange - Create a test enum without description
        var status = TestEnum.ValueWithoutDescription;

        // Act
        var description = EnumHelper.GetDescription(status);

        // Assert
        Assert.Equal("ValueWithoutDescription", description);
    }

    [Fact(DisplayName = "EnumHelper.GetDescription: Returns empty string for null enum")]
    public void GetDescription_ReturnsEmptyStringForNull()
    {
        // Act
        var description = EnumHelper.GetDescription(null!);

        // Assert
        Assert.Equal(string.Empty, description);
    }

    [Fact(DisplayName = "EnumHelper.GetDescription: Works with LoanReturnStatus enum")]
    public void GetDescription_WorksWithLoanReturnStatus()
    {
        // Arrange
        var status = LoanReturnStatus.LoanNotFound;

        // Act
        var description = EnumHelper.GetDescription(status);

        // Assert
        Assert.Equal("Loan not found.", description);
    }

    [Fact(DisplayName = "EnumHelper.GetDescription: Works with MembershipRenewalStatus enum")]
    public void GetDescription_WorksWithMembershipRenewalStatus()
    {
        // Arrange
        var status = MembershipRenewalStatus.TooEarlyToRenew;

        // Act
        var description = EnumHelper.GetDescription(status);

        // Assert
        Assert.Equal("It is too early to renew the membership.", description);
    }

    [Fact(DisplayName = "EnumHelper.GetDescription: Handles all LoanExtensionStatus values")]
    public void GetDescription_HandlesAllLoanExtensionStatusValues()
    {
        // Arrange & Act & Assert
        Assert.Equal("Book loan extension was successful.", EnumHelper.GetDescription(LoanExtensionStatus.Success));
        Assert.Equal("Loan not found.", EnumHelper.GetDescription(LoanExtensionStatus.LoanNotFound));
        Assert.Equal("Cannot extend book loan as it already has expired. Return the book instead.", EnumHelper.GetDescription(LoanExtensionStatus.LoanExpired));
        Assert.Equal("Cannot extend book loan due to expired patron's membership.", EnumHelper.GetDescription(LoanExtensionStatus.MembershipExpired));
        Assert.Equal("Cannot extend book loan as the book is already returned.", EnumHelper.GetDescription(LoanExtensionStatus.LoanReturned));
        Assert.Equal("Cannot extend book loan due to an error.", EnumHelper.GetDescription(LoanExtensionStatus.Error));
    }

    [Fact(DisplayName = "EnumHelper.GetDescription: Handles all LoanReturnStatus values")]
    public void GetDescription_HandlesAllLoanReturnStatusValues()
    {
        // Arrange & Act & Assert
        Assert.Equal("Book was successfully returned.", EnumHelper.GetDescription(LoanReturnStatus.Success));
        Assert.Equal("Loan not found.", EnumHelper.GetDescription(LoanReturnStatus.LoanNotFound));
        Assert.Equal("Cannot return book as the book is already returned.", EnumHelper.GetDescription(LoanReturnStatus.AlreadyReturned));
        Assert.Equal("Cannot return book due to an error.", EnumHelper.GetDescription(LoanReturnStatus.Error));
    }

    [Fact(DisplayName = "EnumHelper.GetDescription: Handles all MembershipRenewalStatus values")]
    public void GetDescription_HandlesAllMembershipRenewalStatusValues()
    {
        // Arrange & Act & Assert
        Assert.Equal("Membership renewal was successful.", EnumHelper.GetDescription(MembershipRenewalStatus.Success));
        Assert.Equal("Patron not found.", EnumHelper.GetDescription(MembershipRenewalStatus.PatronNotFound));
        Assert.Equal("It is too early to renew the membership.", EnumHelper.GetDescription(MembershipRenewalStatus.TooEarlyToRenew));
        Assert.Equal("Cannot renew membership due to an outstanding loan.", EnumHelper.GetDescription(MembershipRenewalStatus.LoanNotReturned));
        Assert.Equal("Cannot renew membership due to an error.", EnumHelper.GetDescription(MembershipRenewalStatus.Error));
    }

    // Test enum without description attribute
    private enum TestEnum
    {
        ValueWithoutDescription
    }
}
