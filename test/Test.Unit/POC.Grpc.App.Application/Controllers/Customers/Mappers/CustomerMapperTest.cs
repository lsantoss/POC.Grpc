using Google.Protobuf.WellKnownTypes;
using POC.Grpc.App.Application.Controllers.Customers.Mappers;
using POC.Grpc.App.Application.Models.Customers;
using POC.Grpc.Client.Lib.Protos.Customers.Services;
using ApiGender = POC.Grpc.Client.Lib.Protos.Customers.Services.Gender;
using Gender = POC.Grpc.App.Application.Enums.Gender;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Controllers.Customers.Mappers;

[TestFixture]
[TestOf(typeof(CustomerMapper))]
[Category("Unit")]
internal class CustomerMapperTest
{
    private static readonly Timestamp _birth = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc).ToTimestamp();

    [Test]
    [Description("Verifies that all the data of the form is mapped to an insertion, with the birth date at midnight in UTC.")]
    public void ToInsertRequest_ValidViewModel_ShouldMapAllFields()
    {
        //Arrange
        var viewModel = new CustomerViewModel { Id = 5, Name = "Maria da Silva Souza", Birth = new DateTime(1990, 5, 20), Active = true, Gender = Gender.Female, CashBalance = 10.5 };

        //Act
        var request = viewModel.ToInsertRequest();

        //Assert
        Assert.That(request, Is.EqualTo(new InsertRequest { Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = ApiGender.Female, CashBalance = 10.5 }));
    }

    [Test]
    [Description("Verifies that all the data of the form is mapped to an update, with the id of the customer and the birth date at midnight in UTC.")]
    public void ToUpdateRequest_ValidViewModel_ShouldMapAllFields()
    {
        //Arrange
        var viewModel = new CustomerViewModel { Id = 5, Name = "Maria da Silva Souza", Birth = new DateTime(1990, 5, 20), Active = true, Gender = Gender.Female, CashBalance = 10.5 };

        //Act
        var request = viewModel.ToUpdateRequest();

        //Assert
        Assert.That(request, Is.EqualTo(new UpdateRequest { Id = 5, Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = ApiGender.Female, CashBalance = 10.5 }));
    }

    [Test]
    [Description("Verifies that the id of the form is mapped to a deletion.")]
    public void ToDeleteRequest_ValidViewModel_ShouldMapId()
    {
        //Arrange
        var viewModel = new CustomerViewModel { Id = 5 };

        //Act
        var request = viewModel.ToDeleteRequest();

        //Assert
        Assert.That(request, Is.EqualTo(new DeleteRequest { Id = 5 }));
    }

    [Test]
    [Description("Verifies that all the data of a customer of the API is mapped to the model of the pages.")]
    public void ToViewModel_ValidCustomer_ShouldMapAllFields()
    {
        //Arrange
        var customer = new Customer { Id = 5, Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = ApiGender.Female, CashBalance = 10.5 };

        //Act
        var viewModel = customer.ToViewModel();

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(viewModel.Id, Is.EqualTo(5));
            Assert.That(viewModel.Name, Is.EqualTo("Maria da Silva Souza"));
            Assert.That(viewModel.Birth, Is.EqualTo(new DateTime(1990, 5, 20)));
            Assert.That(viewModel.Active, Is.True);
            Assert.That(viewModel.Gender, Is.EqualTo(Gender.Female));
            Assert.That(viewModel.CashBalance, Is.EqualTo(10.5));
        }
    }

    [Test]
    [Description("Verifies that a customer without birth date is mapped without a date.")]
    public void ToViewModel_CustomerWithoutBirth_ShouldMapWithoutBirth()
    {
        //Arrange
        var customer = new Customer { Id = 5 };

        //Act
        var viewModel = customer.ToViewModel();

        //Assert
        Assert.That(viewModel.Birth, Is.Null);
    }
}
