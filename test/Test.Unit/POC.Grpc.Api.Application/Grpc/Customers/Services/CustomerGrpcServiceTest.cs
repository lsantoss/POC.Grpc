extern alias Api;

using Api::POC.Grpc.Api.Application.Grpc.Customers.Services;
using Api::POC.Grpc.Client.Lib.Protos.Customers.Services;
using Google.Protobuf.WellKnownTypes;

namespace POC.Grpc.Test.Unit.POC.Grpc.Api.Application.Grpc.Customers.Services;

[TestFixture]
[TestOf(typeof(CustomerGrpcService))]
[Category("Unit")]
internal class CustomerGrpcServiceTest
{
    private const string SuccessMessage = "Operation completed successfully";
    private const string NotFoundMessage = "Customer not found.";
    private const string RequiredNameMessage = "Name is required.";
    private const string RequiredGenderMessage = "Gender is required.";

    private static readonly Timestamp _birth = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc).ToTimestamp();

    private CustomerGrpcService _service;

    [SetUp]
    public async Task SetUp()
    {
        _service = new CustomerGrpcService();

        foreach (var customer in (await ListAsync()).ToList())
            await _service.Delete(new DeleteRequest { Id = customer.Id }, null);
    }

    [Test]
    [Description("Verifies that an existing customer is returned with all its data.")]
    public async Task Get_ExistingId_ShouldReturnCustomer()
    {
        //Arrange
        await _service.Insert(new InsertRequest { Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = Gender.Female, CashBalance = 10.5 }, null);

        //Act
        var response = await _service.Get(new GetRequest { Id = 1 }, null);

        //Assert
        Assert.That(response.Customer, Is.EqualTo(new Api::POC.Grpc.Client.Lib.Protos.Customers.Services.Customer
        {
            Id = 1,
            Name = "Maria da Silva Souza",
            Birth = _birth,
            Active = true,
            Gender = Gender.Female,
            CashBalance = 10.5
        }));
    }

    [Test]
    [Description("Verifies that an unknown id returns no customer.")]
    public async Task Get_UnknownId_ShouldReturnWithoutCustomer()
    {
        //Act
        var response = await _service.Get(new GetRequest { Id = 99 }, null);

        //Assert
        Assert.That(response.Customer, Is.Null);
    }

    [Test]
    [Description("Verifies that the list is empty when there are no customers.")]
    public async Task List_WithoutCustomers_ShouldReturnEmpty()
    {
        //Act
        var response = await _service.List(new Empty(), null);

        //Assert
        Assert.That(response.Items, Is.Empty);
    }

    [Test]
    [Description("Verifies that the customers are sorted by id, even after one of them is updated.")]
    public async Task List_UpdatedCustomer_ShouldKeepOrder()
    {
        //Arrange
        await InsertAsync("First Test Customer", "Second Test Customer");
        await _service.Update(CreateUpdateRequest(1, "Updated Test Customer"), null);

        //Act
        var response = await _service.List(new Empty(), null);

        //Assert
        Assert.That(response.Items.Select(x => (x.Id, x.Name)), Is.EqualTo([(1L, "Updated Test Customer"), (2L, "Second Test Customer")]));
    }

    [Test]
    [Description("Verifies that each new customer receives the number after the highest id.")]
    public async Task Insert_ManyCustomers_ShouldGenerateNextId()
    {
        //Arrange
        await InsertAsync("First Test Customer", "Second Test Customer", "Third Test Customer");
        await _service.Delete(new DeleteRequest { Id = 1 }, null);

        //Act
        var response = await _service.Insert(CreateInsertRequest("Fourth Test Customer"), null);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, Is.EqualTo(new OperationResultResponse { Success = true, Reasons = { SuccessMessage } }));
            Assert.That(customers.Select(x => x.Id), Is.EqualTo([2L, 3L, 4L]));
        }
    }

    [Test]
    [Description("Verifies that invalid data is not inserted, and that the reasons have the message of each invalid field.")]
    public async Task Insert_InvalidData_ShouldReturnFailure()
    {
        //Arrange
        var request = CreateInsertRequest(string.Empty);
        request.Gender = Gender.Unknown;

        //Act
        var response = await _service.Insert(request, null);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, Is.EqualTo(new OperationResultResponse { Success = false, Reasons = { RequiredNameMessage, RequiredGenderMessage } }));
            Assert.That(customers, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that an existing customer is replaced by the new data, and that the others are kept.")]
    public async Task Update_ExistingId_ShouldReplaceData()
    {
        //Arrange
        await InsertAsync("First Test Customer", "Second Test Customer");
        var birth = new DateTime(2000, 1, 2, 0, 0, 0, DateTimeKind.Utc).ToTimestamp();

        //Act
        var response = await _service.Update(new UpdateRequest { Id = 2, Name = "Updated Test Customer", Birth = birth, Active = true, Gender = Gender.Female, CashBalance = 7 }, null);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, Is.EqualTo(new OperationResultResponse { Success = true, Reasons = { SuccessMessage } }));
            Assert.That(customers.Select(x => x.Name), Is.EqualTo(["First Test Customer", "Updated Test Customer"]));
            Assert.That(customers[1].Birth, Is.EqualTo(birth));
            Assert.That(customers[1].Active, Is.True);
            Assert.That(customers[1].Gender, Is.EqualTo(Gender.Female));
            Assert.That(customers[1].CashBalance, Is.EqualTo(7));
        }
    }

    [Test]
    [Description("Verifies that invalid data does not change the customer, and that the reasons have the message of each invalid field.")]
    public async Task Update_InvalidData_ShouldReturnFailure()
    {
        //Arrange
        await InsertAsync("First Test Customer");
        var request = CreateUpdateRequest(1, string.Empty);
        request.Gender = Gender.Unknown;

        //Act
        var response = await _service.Update(request, null);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, Is.EqualTo(new OperationResultResponse { Success = false, Reasons = { RequiredNameMessage, RequiredGenderMessage } }));
            Assert.That(customers.Select(x => x.Name), Is.EqualTo(["First Test Customer"]));
        }
    }

    [Test]
    [Description("Verifies that updating an unknown customer fails without changing the others.")]
    public async Task Update_UnknownId_ShouldReturnFailure()
    {
        //Arrange
        await InsertAsync("First Test Customer");

        //Act
        var response = await _service.Update(CreateUpdateRequest(99, "Updated Test Customer"), null);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, Is.EqualTo(new OperationResultResponse { Success = false, Reasons = { NotFoundMessage } }));
            Assert.That(customers.Select(x => x.Name), Is.EqualTo(["First Test Customer"]));
        }
    }

    [Test]
    [Description("Verifies that only the customer of the id is deleted.")]
    public async Task Delete_ExistingId_ShouldRemoveCustomer()
    {
        //Arrange
        await InsertAsync("First Test Customer", "Second Test Customer");

        //Act
        var response = await _service.Delete(new DeleteRequest { Id = 1 }, null);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, Is.EqualTo(new OperationResultResponse { Success = true, Reasons = { SuccessMessage } }));
            Assert.That(customers.Select(x => x.Name), Is.EqualTo(["Second Test Customer"]));
        }
    }

    [Test]
    [Description("Verifies that deleting an unknown customer fails without changing the others.")]
    public async Task Delete_UnknownId_ShouldReturnFailure()
    {
        //Arrange
        await InsertAsync("First Test Customer");

        //Act
        var response = await _service.Delete(new DeleteRequest { Id = 99 }, null);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response, Is.EqualTo(new OperationResultResponse { Success = false, Reasons = { NotFoundMessage } }));
            Assert.That(customers.Select(x => x.Name), Is.EqualTo(["First Test Customer"]));
        }
    }

    private async Task<IList<Api::POC.Grpc.Client.Lib.Protos.Customers.Services.Customer>> ListAsync() => (await _service.List(new Empty(), null)).Items;

    private async Task InsertAsync(params string[] names)
    {
        foreach (var name in names)
            await _service.Insert(CreateInsertRequest(name), null);
    }

    private static InsertRequest CreateInsertRequest(string name) => new() { Name = name, Birth = _birth, Gender = Gender.Female, CashBalance = 10.5 };

    private static UpdateRequest CreateUpdateRequest(long id, string name) => new() { Id = id, Name = name, Birth = _birth, Gender = Gender.Female, CashBalance = 10.5 };
}
