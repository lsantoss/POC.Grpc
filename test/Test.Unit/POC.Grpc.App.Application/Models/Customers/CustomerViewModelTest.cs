using POC.Grpc.App.Application.Enums;
using POC.Grpc.App.Application.Models.Customers;
using System.ComponentModel.DataAnnotations;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Models.Customers;

[TestFixture]
[TestOf(typeof(CustomerViewModel))]
[Category("Unit")]
internal class CustomerViewModelTest
{
    [Test]
    [Description("Verifies that a new customer has the default values.")]
    public void Constructor_WithoutParameters_ShouldSetDefaultValues()
    {
        //Act
        var customer = new CustomerViewModel();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(customer.Id, Is.Zero);
            Assert.That(customer.Name, Is.Null);
            Assert.That(customer.Birth, Is.Null);
            Assert.That(customer.Active, Is.False);
            Assert.That(customer.Gender, Is.Null);
            Assert.That(customer.CashBalance, Is.Null);
        }
    }

    [Test]
    [Description("Verifies that a customer with all the fields within their limits is valid.")]
    [TestCaseSource(typeof(CustomerViewModelTestCaseSource), nameof(CustomerViewModelTestCaseSource.Validate_FilledFields_ShouldBeValid))]
    public void Validate_FilledFields_ShouldBeValid(CustomerViewModel customer)
    {
        //Act
        var results = Validate(customer);

        //Assert
        Assert.That(results, Is.Empty);
    }

    [Test]
    [Description("Verifies that a customer with a missing or invalid value is not valid, with the message of the field.")]
    [TestCaseSource(typeof(CustomerViewModelTestCaseSource), nameof(CustomerViewModelTestCaseSource.Validate_InvalidField_ShouldReturnMessage))]
    public void Validate_InvalidField_ShouldReturnMessage(CustomerViewModel customer, string expectedField, string expectedMessage)
    {
        //Act
        var results = Validate(customer);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(results.SelectMany(x => x.MemberNames), Is.All.EqualTo(expectedField).And.Not.Empty);
            Assert.That(results.Select(x => x.ErrorMessage), Is.All.EqualTo(expectedMessage).And.Not.Empty);
        }
    }

    private static List<ValidationResult> Validate(CustomerViewModel customer)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(customer, new ValidationContext(customer), results, validateAllProperties: true);
        return results;
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerViewModelTestCaseSource
{
    private const string ValidName = "Maria da Silva Souza";

    private static readonly DateTime _validBirth = new(1990, 5, 20);

    public static readonly object[] Validate_FilledFields_ShouldBeValid =
    [
        new object[] { Create(1, ValidName, _validBirth, Gender.Female, 10.5) },
        new object[] { Create(long.MaxValue - 1, ValidName, _validBirth, Gender.Female, 10.5) },
        new object[] { Create(1, new string('a', 15), _validBirth, Gender.Female, 10.5) },
        new object[] { Create(1, new string('a', 100), _validBirth, Gender.Female, 10.5) },
        new object[] { Create(1, ValidName, DateTime.Today, Gender.Female, 10.5) },
        new object[] { Create(1, ValidName, _validBirth, Gender.Male, 10.5) },
        new object[] { Create(1, ValidName, _validBirth, Gender.Female, 0) },
        new object[] { Create(1, ValidName, _validBirth, Gender.Female, -5) }
    ];

    public static readonly object[] Validate_InvalidField_ShouldReturnMessage =
    [
        new object[] { Create(0, ValidName, _validBirth, Gender.Female, 10.5), "Id", "Id must be greater than 0 and less than the maximum allowed." },
        new object[] { Create(1, null, _validBirth, Gender.Female, 10.5), "Name", "Name is required." },
        new object[] { Create(1, string.Empty, _validBirth, Gender.Female, 10.5), "Name", "Name is required." },
        new object[] { Create(1, " ", _validBirth, Gender.Female, 10.5), "Name", "Name is required." },
        new object[] { Create(1, new string('a', 14), _validBirth, Gender.Female, 10.5), "Name", "Name must be at least 15 characters long." },
        new object[] { Create(1, new string('a', 101), _validBirth, Gender.Female, 10.5), "Name", "Name must not exceed 100 characters." },
        new object[] { Create(1, ValidName, null, Gender.Female, 10.5), "Birth", "Birth date is required." },
        new object[] { Create(1, ValidName, DateTime.Today.AddDays(2), Gender.Female, 10.5), "Birth", "Birth date cannot be greater than today's date." },
        new object[] { Create(1, ValidName, _validBirth, null, 10.5), "Gender", "Gender is required." },
        new object[] { Create(1, ValidName, _validBirth, (Gender)0, 10.5), "Gender", "Gender is required." },
        new object[] { Create(1, ValidName, _validBirth, (Gender)3, 10.5), "Gender", "Gender is required." },
        new object[] { Create(1, ValidName, _validBirth, Gender.Female, null), "CashBalance", "Cash balance is required." },
        new object[] { Create(1, ValidName, _validBirth, Gender.Female, double.NaN), "CashBalance", "Cash balance is invalid." },
        new object[] { Create(1, ValidName, _validBirth, Gender.Female, double.PositiveInfinity), "CashBalance", "Cash balance is invalid." }
    ];

    private static CustomerViewModel Create(long id, string name, DateTime? birth, Gender? gender, double? cashBalance)
    {
        return new CustomerViewModel
        {
            Id = id,
            Name = name,
            Birth = birth,
            Gender = gender,
            CashBalance = cashBalance
        };
    }
}
