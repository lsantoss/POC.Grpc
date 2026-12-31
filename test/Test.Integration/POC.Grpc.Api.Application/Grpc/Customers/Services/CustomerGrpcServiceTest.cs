extern alias Api;

using Api::POC.Grpc.Api.Application.Grpc.Customers.Services;
using Google.Protobuf.WellKnownTypes;
using POC.Grpc.Client.Lib.Protos.Customers.Services;

namespace POC.Grpc.Test.Integration.POC.Grpc.Api.Application.Grpc.Customers.Services;

[TestFixture]
[TestOf(typeof(CustomerGrpcService))]
[Category("Integration")]
internal class CustomerGrpcServiceTest
{
    private ApplicationFactory _factory;

    [OneTimeSetUp]
    public void OneTimeSetUp() => _factory = new ApplicationFactory();

    [OneTimeTearDown]
    public void OneTimeTearDown() => _factory.Dispose();

    [SetUp]
    public async Task SetUp()
    {
        var customers = await _factory.Customers.ListAsync(new Empty());

        foreach (var customer in customers.Items)
            await _factory.Customers.DeleteAsync(new DeleteRequest { Id = customer.Id });
    }

    [Test]
    [Description("Verifies that every field of an inserted customer is the same after the trip through gRPC.")]
    public async Task Insert_ValidCustomer_ShouldReturnSameData()
    {
        //Arrange
        var birth = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc).ToTimestamp();

        //Act
        var result = await _factory.Customers.InsertAsync(new InsertRequest { Name = "José da Silva Souza", Birth = birth, Active = true, Gender = Gender.Female, CashBalance = 10.5 });

        //Assert
        var customer = (await _factory.Customers.GetAsync(new GetRequest { Id = 1 })).Customer;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Success, Is.True);
            Assert.That(customer.Id, Is.EqualTo(1));
            Assert.That(customer.Name, Is.EqualTo("José da Silva Souza"));
            Assert.That(customer.Birth, Is.EqualTo(birth));
            Assert.That(customer.Active, Is.True);
            Assert.That(customer.Gender, Is.EqualTo(Gender.Female));
            Assert.That(customer.CashBalance, Is.EqualTo(10.5));
        }
    }

    [Test]
    [Description("Verifies that a request without data is rejected with one message for each required field, and that nothing is inserted.")]
    public async Task Insert_EmptyRequest_ShouldReturnFailure()
    {
        //Act
        var result = await _factory.Customers.InsertAsync(new InsertRequest());

        //Assert
        var customers = await _factory.Customers.ListAsync(new Empty());
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Success, Is.False);
            Assert.That(result.Reasons, Is.EqualTo(["Name is required.", "Birth date is required.", "Gender is required."]));
            Assert.That(customers.Items, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that the response has no customer when the id does not exist.")]
    public async Task Get_UnknownId_ShouldReturnWithoutCustomer()
    {
        //Act
        var response = await _factory.Customers.GetAsync(new GetRequest { Id = 99 });

        //Assert
        Assert.That(response.Customer, Is.Null);
    }
}
