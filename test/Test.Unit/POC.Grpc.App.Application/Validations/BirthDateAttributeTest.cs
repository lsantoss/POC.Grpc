using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using POC.Grpc.App.Application.Validations;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Validations;

[TestFixture]
[TestOf(typeof(BirthDateAttribute))]
[Category("Unit")]
internal class BirthDateAttributeTest
{
    [Test]
    [Description("Verifies that a date until today is valid, and that a missing date is left to the required validation.")]
    [TestCaseSource(typeof(BirthDateAttributeTestCaseSource), nameof(BirthDateAttributeTestCaseSource.IsValid_UntilToday_ShouldReturnTrue))]
    public void IsValid_UntilToday_ShouldReturnTrue(DateTime? date)
    {
        //Act
        var isValid = new BirthDateAttribute().IsValid(date);

        //Assert
        Assert.That(isValid, Is.True);
    }

    [Test]
    [Description("Verifies that a date after today is not valid.")]
    public void IsValid_AfterToday_ShouldReturnFalse()
    {
        //Act
        var isValid = new BirthDateAttribute().IsValid(DateTime.Today.AddDays(2));

        //Assert
        Assert.That(isValid, Is.False);
    }

    [Test]
    [Description("Verifies that the field of the page receives today as its limit, with the message of the attribute.")]
    public void AddValidation_FieldAttributes_ShouldAddLimitAndMessage()
    {
        //Arrange
        var attributes = new Dictionary<string, string>();
        var metadataProvider = new EmptyModelMetadataProvider();
        var context = new ClientModelValidationContext(new ActionContext(), metadataProvider.GetMetadataForType(typeof(DateTime?)), metadataProvider, attributes);

        //Act
        new BirthDateAttribute { ErrorMessage = "Invalid date." }.AddValidation(context);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(attributes["max"], Is.EqualTo(DateTime.Today.ToString("yyyy-MM-dd")));
            Assert.That(attributes["data-msg-max"], Is.EqualTo("Invalid date."));
        }
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class BirthDateAttributeTestCaseSource
{
    public static readonly object[] IsValid_UntilToday_ShouldReturnTrue =
    [
        new object[] { null },
        new object[] { new DateTime(1990, 5, 20) },
        new object[] { DateTime.Today }
    ];
}
