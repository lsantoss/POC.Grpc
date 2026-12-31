using POC.Grpc.App.Application.Enums;
using ApiGender = POC.Grpc.Client.Lib.Protos.Customers.Services.Gender;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Enums;

[TestFixture]
[TestOf(typeof(Gender))]
[Category("Unit")]
internal class GenderTest
{
    [Test]
    [Description("Verifies that each gender keeps the number that the pages send to the controller.")]
    [TestCaseSource(typeof(GenderTestCaseSource), nameof(GenderTestCaseSource.Value_EachGender_ShouldKeepNumber))]
    public void Value_EachGender_ShouldKeepNumber(Gender gender, int expected)
    {
        //Act
        var value = (int)gender;

        //Assert
        Assert.That(value, Is.EqualTo(expected));
    }

    [Test]
    [Description("Verifies that the genders of the pages have the same names and numbers as the ones of the .proto file, except Unknown, which cannot be chosen.")]
    public void Value_AllGenders_ShouldMatchProto()
    {
        //Act
        var genders = Enum.GetValues<Gender>().Select(x => (x.ToString(), (int)x));

        //Assert
        Assert.That(genders, Is.EquivalentTo(Enum.GetValues<ApiGender>().Where(x => x != ApiGender.Unknown).Select(x => (x.ToString(), (int)x))));
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class GenderTestCaseSource
{
    public static readonly object[] Value_EachGender_ShouldKeepNumber =
    [
        new object[] { Gender.Male, 1 },
        new object[] { Gender.Female, 2 }
    ];
}
