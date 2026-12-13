using PhoneBook.EntityFramework;
namespace PhoneBook.UnitTests;

[TestClass]
public class ValidationTests
{
    [TestMethod]
    public void IsValidEmail_NormalEmail_ReturnsTrue()
    {
        var result = Validation.IsValidEmail("joel@example.com");
        Assert.IsTrue(result);

    }

    [TestMethod]
    public void IsValidEmail_EmptyString_ReturnsFalse()
    {
        var email = Validation.IsValidEmail("");

        Assert.IsFalse(email);
    }

    [TestMethod]
    public void IsValidEmail_MissingAtSymbol_ReturnsFalse()
    {
        var email = Validation.IsValidEmail("joelexample.com");

        Assert.IsFalse(email);
    }

    [TestMethod]
    [DataRow("447913123456")]
    [DataRow("-------")]
    [DataRow("+44abc")]
    [DataRow("+44")]
    public void IsValidPhone_InvalidFormat_ReturnsFalse(string phone)
    {
        var result = Validation.IsValidPhone(phone);
        Assert.IsFalse(result);
    }

    [TestMethod]
    [DataRow("+447913123456")]
    public void IsValidPhone_ValidFormat_ReturnsTrue(string phone)
    {
        var result = Validation.IsValidPhone(phone);

        Assert.IsTrue(result);
    }

}
