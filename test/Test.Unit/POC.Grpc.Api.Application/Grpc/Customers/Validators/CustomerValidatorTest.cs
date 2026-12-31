extern alias Api;

using Api::POC.Grpc.Api.Application.Grpc.Customers.Validators;
using Api::POC.Grpc.Client.Lib.Protos.Customers.Services;
using Google.Protobuf.WellKnownTypes;

namespace POC.Grpc.Test.Unit.POC.Grpc.Api.Application.Grpc.Customers.Validators;

[TestFixture]
[TestOf(typeof(CustomerValidator))]
[Category("Unit")]
internal class CustomerValidatorTest
{
    [Test]
    [Description("Verifies that data within the limits has no errors.")]
    [TestCaseSource(typeof(CustomerValidatorTestCaseSource), nameof(CustomerValidatorTestCaseSource.Validate_ValidData_ShouldReturnEmpty))]
    public void Validate_ValidData_ShouldReturnEmpty(string name, Timestamp birth, Gender gender, double cashBalance)
    {
        //Arrange
        var customer = new Customer { Name = name, Birth = birth, Gender = gender, CashBalance = cashBalance };

        //Act
        var errors = customer.Validate();

        //Assert
        Assert.That(errors, Is.Empty);
    }

    [Test]
    [Description("Verifies that a missing or invalid value returns only the message of its field.")]
    [TestCaseSource(typeof(CustomerValidatorTestCaseSource), nameof(CustomerValidatorTestCaseSource.Validate_InvalidField_ShouldReturnMessage))]
    public void Validate_InvalidField_ShouldReturnMessage(string name, Timestamp birth, Gender gender, double cashBalance, string expectedMessage)
    {
        //Arrange
        var customer = new Customer { Name = name, Birth = birth, Gender = gender, CashBalance = cashBalance };

        //Act
        var errors = customer.Validate();

        //Assert
        Assert.That(errors, Is.EqualTo([expectedMessage]));
    }

    [Test]
    [Description("Verifies that a customer without data returns one message for each required field.")]
    public void Validate_EmptyCustomer_ShouldReturnAllMessages()
    {
        //Arrange
        var customer = new Customer();

        //Act
        var errors = customer.Validate();

        //Assert
        Assert.That(errors, Is.EqualTo(["Name is required.", "Birth date is required.", "Gender is required."]));
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerValidatorTestCaseSource
{
    private const string ValidName = "Maria da Silva Souza";
    private const string InvalidBirthMessage = "Birth date is invalid.";
    private const string FutureBirthMessage = "Birth date cannot be greater than today's date.";
    private const string InvalidCashBalanceMessage = "Cash balance is invalid.";

    private static readonly Timestamp _validBirth = CreateBirth(new DateTime(1990, 5, 20));

    public static readonly object[] Validate_ValidData_ShouldReturnEmpty =
    [
        new object[] { ValidName, _validBirth, Gender.Female, 10.5 },
        new object[] { new string('a', 15), _validBirth, Gender.Female, 10.5 },
        new object[] { new string('a', 100), _validBirth, Gender.Female, 10.5 },
        new object[] { ValidName, CreateBirth(DateTime.MinValue), Gender.Female, 10.5 },
        new object[] { ValidName, CreateBirth(DateTime.Today), Gender.Female, 10.5 },
        new object[] { ValidName, CreateBirth(DateTime.UtcNow.AddHours(13)), Gender.Female, 10.5 },
        new object[] { ValidName, _validBirth, Gender.Male, 10.5 },
        new object[] { ValidName, _validBirth, Gender.Female, 0 },
        new object[] { ValidName, _validBirth, Gender.Female, -5 },
        new object[] { ValidName, _validBirth, Gender.Female, double.MinValue },
        new object[] { ValidName, _validBirth, Gender.Female, double.MaxValue }
    ];

    public static readonly object[] Validate_InvalidField_ShouldReturnMessage =
    [
        new object[] { string.Empty, _validBirth, Gender.Female, 10.5, "Name is required." },
        new object[] { " ", _validBirth, Gender.Female, 10.5, "Name is required." },
        new object[] { new string('a', 14), _validBirth, Gender.Female, 10.5, "Name must be at least 15 characters long." },
        new object[] { new string('a', 101), _validBirth, Gender.Female, 10.5, "Name must not exceed 100 characters." },
        new object[] { ValidName, null, Gender.Female, 10.5, "Birth date is required." },
        new object[] { ValidName, new Timestamp { Seconds = CreateBirth(DateTime.MinValue).Seconds - 1 }, Gender.Female, 10.5, InvalidBirthMessage },
        new object[] { ValidName, new Timestamp { Nanos = -1 }, Gender.Female, 10.5, InvalidBirthMessage },
        new object[] { ValidName, new Timestamp { Nanos = 1_000_000_000 }, Gender.Female, 10.5, InvalidBirthMessage },
        new object[] { ValidName, CreateBirth(DateTime.UtcNow.AddHours(15)), Gender.Female, 10.5, FutureBirthMessage },
        new object[] { ValidName, new Timestamp { Seconds = long.MaxValue }, Gender.Female, 10.5, FutureBirthMessage },
        new object[] { ValidName, _validBirth, Gender.Unknown, 10.5, "Gender is required." },
        new object[] { ValidName, _validBirth, (Gender)3, 10.5, "Gender is required." },
        new object[] { ValidName, _validBirth, Gender.Female, double.NaN, InvalidCashBalanceMessage },
        new object[] { ValidName, _validBirth, Gender.Female, double.PositiveInfinity, InvalidCashBalanceMessage },
        new object[] { ValidName, _validBirth, Gender.Female, double.NegativeInfinity, InvalidCashBalanceMessage }
    ];

    private static Timestamp CreateBirth(DateTime date) => DateTime.SpecifyKind(date, DateTimeKind.Utc).ToTimestamp();
}
