using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using POC.Grpc.App.Application.Controllers.Customers;
using POC.Grpc.App.Application.Models.Customers;
using POC.Grpc.Client.Lib.Protos.Customers.Services;
using ApiCustomer = POC.Grpc.Client.Lib.Protos.Customers.Services.Customer;
using ApiGender = POC.Grpc.Client.Lib.Protos.Customers.Services.Gender;
using Gender = POC.Grpc.App.Application.Enums.Gender;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Controllers.Customers;

[TestFixture]
[TestOf(typeof(CustomerController))]
[Category("Unit")]
internal class CustomerControllerTest
{
    private FakeCustomerServiceClient _client;
    private CustomerController _controller;

    [SetUp]
    public void SetUp()
    {
        _client = new FakeCustomerServiceClient();
        _controller = new CustomerController(_client) { TempData = new TempDataDictionary(new DefaultHttpContext(), new FakeTempDataProvider()) };
    }

    [TearDown]
    public void TearDown() => _controller.Dispose();

    [Test]
    [Description("Verifies that the list has the customers of the API, in the same order.")]
    public async Task Index_WithCustomers_ShouldReturnModels()
    {
        //Arrange
        _client.Response = new ListResponse { Items = { CustomerControllerTestCaseSource.CreateCustomer(1), CustomerControllerTestCaseSource.CreateCustomer(2) } };

        //Act
        var result = (ViewResult)await _controller.Index();

        //Assert
        Assert.That(((IEnumerable<CustomerViewModel>)result.Model).Select(x => x.Id), Is.EqualTo([1, 2]));
    }

    [Test]
    [Description("Verifies that a customer without birth date is displayed without a date.")]
    public async Task Index_CustomerWithoutBirth_ShouldReturnModelWithoutBirth()
    {
        //Arrange
        _client.Response = new ListResponse { Items = { new ApiCustomer { Id = 1 } } };

        //Act
        var result = (ViewResult)await _controller.Index();

        //Assert
        Assert.That(((IEnumerable<CustomerViewModel>)result.Model).Single().Birth, Is.Null);
    }

    [Test]
    [Description("Verifies that the page to create a customer has no data.")]
    public void Create_Get_ShouldReturnEmptyForm()
    {
        //Act
        var result = (ViewResult)_controller.Create();

        //Assert
        Assert.That(result.Model, Is.Null);
    }

    [Test]
    [Description("Verifies that each page of one customer has the data returned by the API for the requested id.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Get_ExistingCustomer_ShouldReturnModel))]
    public async Task Get_ExistingCustomer_ShouldReturnModel(string action)
    {
        //Arrange
        _client.Response = new GetResponse { Customer = CustomerControllerTestCaseSource.CreateCustomer(5) };

        //Act
        var result = (ViewResult)await GetAsync(action, 5);

        //Assert
        var model = (CustomerViewModel)result.Model;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_client.Request, Is.EqualTo(new GetRequest { Id = 5 }));
            Assert.That(model.Id, Is.EqualTo(5));
            Assert.That(model.Name, Is.EqualTo("Maria da Silva Souza"));
            Assert.That(model.Birth, Is.EqualTo(new DateTime(1990, 5, 20)));
            Assert.That(model.Active, Is.True);
            Assert.That(model.Gender, Is.EqualTo(Gender.Female));
            Assert.That(model.CashBalance, Is.EqualTo(10.5));
        }
    }

    [Test]
    [Description("Verifies that each page of an unknown customer returns to the list with an error message.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Get_UnknownCustomer_ShouldRedirectWithError))]
    public async Task Get_UnknownCustomer_ShouldRedirectWithError(string action)
    {
        //Arrange
        _client.Response = new GetResponse();

        //Act
        var result = (RedirectToActionResult)await GetAsync(action, 99);

        //Assert
        ExpectRedirect(result, "toast-error", "Customer not found.");
    }

    [Test]
    [Description("Verifies that an invalid form is returned with its data, without calling the API.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Post_InvalidModel_ShouldReturnForm))]
    public async Task Post_InvalidModel_ShouldReturnForm(string action)
    {
        //Arrange
        var formData = new CustomerViewModel { Name = "Short name" };
        _controller.ModelState.AddModelError("Name", "Name must be at least 15 characters long.");

        //Act
        var result = (ViewResult)await PostAsync(action, formData);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Model, Is.SameAs(formData));
            Assert.That(_client.Request, Is.Null);
        }
    }

    [Test]
    [Description("Verifies that the id, which does not exist yet, is not validated when a customer is created.")]
    public async Task Create_InvalidId_ShouldBeIgnored()
    {
        //Arrange
        _client.Response = new OperationResultResponse { Success = true, Reasons = { "Message" } };
        _controller.ModelState.AddModelError("Id", "Id is required.");

        //Act
        var result = await _controller.Create(CustomerControllerTestCaseSource.CreateFormData());

        //Assert
        Assert.That(result, Is.TypeOf<RedirectToActionResult>());
    }

    [Test]
    [Description("Verifies that each message of the API is in its own line.")]
    public async Task Create_ManyReasons_ShouldKeepEachMessageInOwnLine()
    {
        //Arrange
        _client.Response = new OperationResultResponse { Reasons = { "First", "Second" } };

        //Act
        var result = (RedirectToActionResult)await _controller.Create(CustomerControllerTestCaseSource.CreateFormData());

        //Assert
        ExpectRedirect(result, "toast-error", "First\nSecond");
    }

    [Test]
    [Description("Verifies that each form sends its data to the API, with the birth date at midnight in UTC.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Post_ValidModel_ShouldSendRequest))]
    public async Task Post_ValidModel_ShouldSendRequest(string action, object expectedRequest)
    {
        //Arrange
        _client.Response = new OperationResultResponse { Success = true, Reasons = { "Message" } };

        //Act
        await PostAsync(action, CustomerControllerTestCaseSource.CreateFormData());

        //Assert
        Assert.That(_client.Request, Is.EqualTo(expectedRequest));
    }

    [Test]
    [Description("Verifies that each form returns to the list with the message of the API, with the type of its result.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Post_ApiResult_ShouldRedirectWithMessage))]
    public async Task Post_ApiResult_ShouldRedirectWithMessage(string action, bool success, string expectedKey)
    {
        //Arrange
        _client.Response = new OperationResultResponse { Success = success, Reasons = { "Message" } };

        //Act
        var result = (RedirectToActionResult)await PostAsync(action, CustomerControllerTestCaseSource.CreateFormData());

        //Assert
        ExpectRedirect(result, expectedKey, "Message");
    }

    private void ExpectRedirect(RedirectToActionResult result, string expectedKey, string expectedMessage)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.ActionName, Is.EqualTo("Index"));
            Assert.That(_controller.TempData.Keys, Is.EqualTo([expectedKey]));
            Assert.That(_controller.TempData[expectedKey], Is.EqualTo(expectedMessage));
        }
    }

    private Task<ActionResult> GetAsync(string action, long id) => action switch
    {
        "Details" => _controller.Details(id),
        "Edit" => _controller.Edit(id),
        _ => _controller.Delete(id)
    };

    private Task<ActionResult> PostAsync(string action, CustomerViewModel formData) => action switch
    {
        "Create" => _controller.Create(formData),
        "Edit" => _controller.Edit(formData),
        _ => _controller.Delete(formData)
    };
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

// Keeps the messages in memory, because there is no request to store them in a cookie.
file class FakeTempDataProvider : ITempDataProvider
{
    public IDictionary<string, object> LoadTempData(HttpContext context) => new Dictionary<string, object>();

    public void SaveTempData(HttpContext context, IDictionary<string, object> values)
    {
    }
}

file static class CustomerControllerTestCaseSource
{
    private static readonly Timestamp _birth = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc).ToTimestamp();

    public static readonly object[] Get_ExistingCustomer_ShouldReturnModel =
    [
        new object[] { "Details" },
        new object[] { "Edit" },
        new object[] { "Delete" }
    ];

    public static readonly object[] Get_UnknownCustomer_ShouldRedirectWithError = Get_ExistingCustomer_ShouldReturnModel;

    public static readonly object[] Post_InvalidModel_ShouldReturnForm =
    [
        new object[] { "Create" },
        new object[] { "Edit" }
    ];

    public static readonly object[] Post_ValidModel_ShouldSendRequest =
    [
        new object[] { "Create", new InsertRequest { Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = ApiGender.Female, CashBalance = 10.5 } },
        new object[] { "Edit", new UpdateRequest { Id = 5, Name = "Maria da Silva Souza", Birth = _birth, Active = true, Gender = ApiGender.Female, CashBalance = 10.5 } },
        new object[] { "Delete", new DeleteRequest { Id = 5 } }
    ];

    public static readonly object[] Post_ApiResult_ShouldRedirectWithMessage =
    [
        new object[] { "Create", true, "toast-success" },
        new object[] { "Create", false, "toast-error" },
        new object[] { "Edit", true, "toast-success" },
        new object[] { "Edit", false, "toast-error" },
        new object[] { "Delete", true, "toast-success" },
        new object[] { "Delete", false, "toast-error" }
    ];

    public static ApiCustomer CreateCustomer(long id)
    {
        return new ApiCustomer
        {
            Id = id,
            Name = "Maria da Silva Souza",
            Birth = _birth,
            Active = true,
            Gender = ApiGender.Female,
            CashBalance = 10.5
        };
    }

    public static CustomerViewModel CreateFormData()
    {
        return new CustomerViewModel
        {
            Id = 5,
            Name = "Maria da Silva Souza",
            Birth = new DateTime(1990, 5, 20),
            Active = true,
            Gender = Gender.Female,
            CashBalance = 10.5
        };
    }
}
