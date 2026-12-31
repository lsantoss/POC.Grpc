extern alias Api;

using Api::POC.Grpc.Api.Application.Grpc.Customers.Mappers;
using Api::POC.Grpc.Client.Lib.Protos.Customers.Services;
using Google.Protobuf.WellKnownTypes;

namespace POC.Grpc.Test.Unit.POC.Grpc.Api.Application.Grpc.Customers.Mappers;

[TestFixture]
[TestOf(typeof(CustomerMapper))]
[Category("Unit")]
internal class CustomerMapperTest
{
    private static readonly Timestamp _birth = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc).ToTimestamp();

    [Test]
    [Description("Verifies that all the data of an insertion is mapped, without an id, which is generated later.")]
    public void ToCustomer_WithInsertRequest_ShouldMapAllFields()
    {
        //Arrange
        var request = new InsertRequest { Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = Gender.Female, CashBalance = 10.5 };

        //Act
        var customer = request.ToCustomer();

        //Assert
        Assert.That(customer, Is.EqualTo(new Customer { Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = Gender.Female, CashBalance = 10.5 }));
    }

    [Test]
    [Description("Verifies that all the data of an update is mapped, with the id of the customer.")]
    public void ToCustomer_WithUpdateRequest_ShouldMapAllFields()
    {
        //Arrange
        var request = new UpdateRequest { Id = 5, Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = Gender.Female, CashBalance = 10.5 };

        //Act
        var customer = request.ToCustomer();

        //Assert
        Assert.That(customer, Is.EqualTo(new Customer { Id = 5, Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = Gender.Female, CashBalance = 10.5 }));
    }
}
