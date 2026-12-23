using Raiva.Domain.Common;
using Raiva.Domain.Customers;

namespace Raiva.Domain.Tests;

public class CustomerPhoneNormalisationTests
{
    [Theory]
    [InlineData("01012345678")]
    [InlineData("201012345678")]
    [InlineData("+201012345678")]
    [InlineData("00201012345678")]
    [InlineData("+20 101-234 5678")]
    [InlineData("010 1234-5678")]
    public void NormalisePhone_Accepts_Valid_Forms_And_Returns_Canonical(string input)
    {
        var result = Customer.NormalisePhone(input);
        Assert.Equal("01012345678", result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("0101234")]
    [InlineData("02012345678")]
    [InlineData("01312345678")]
    [InlineData("010123456789")]
    [InlineData("abcdefghijk")]
    public void NormalisePhone_Rejects_Empty_Short_Or_Invalid_Numbers(string input)
    {
        Assert.Throws<DomainException>(() => Customer.NormalisePhone(input));
    }
}
