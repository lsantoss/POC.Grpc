using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc.Testing;
using POC.Grpc.App.Application.Controllers.Customers;
using POC.Grpc.Client.Lib.Protos.Customers.Services;
using System.Net;
using System.Text.RegularExpressions;

namespace POC.Grpc.Test.Integration.POC.Grpc.App.Application.Controllers.Customers;

[TestFixture]
[TestOf(typeof(CustomerController))]
[Category("Integration")]
internal class CustomerControllerTest
{
    private const string SuccessMessage = "Operation completed successfully";
    private const string NotFoundMessage = "Customer not found.";

    private ApplicationFactory _factory;
    private HttpClient _client;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new ApplicationFactory();
        _client = _factory.App.CreateClient();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [SetUp]
    public async Task SetUp()
    {
        foreach (var customer in (await ListAsync()).Items)
            await _factory.Customers.DeleteAsync(new DeleteRequest { Id = customer.Id });
    }

    [Test]
    [Description("Verifies that the home page has the title, the header, the footer with the current year and the empty list of customers.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Index_WithoutCustomers_ShouldReturnPageWithEmptyList))]
    public async Task Index_WithoutCustomers_ShouldReturnPageWithEmptyList(string url)
    {
        //Act
        var html = await _client.GetStringAsync(url);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("<title>POC.Grpc</title>"));
            Assert.That(html, Does.Match(@"(?s)<header>.*POC\.Grpc.*</header>"));
            Assert.That(html, Does.Match($"(?s)<footer.*&copy; {DateTime.Now.Year} - POC\\.Grpc.*</footer>"));
            Assert.That(html, Does.Contain("No registered customer"));
        }
    }

    [Test]
    [Description("Verifies that a valid customer is sent to the API with the typed data, and that the list has the message of the API.")]
    public async Task Create_ValidCustomer_ShouldInsertInApi()
    {
        //Act
        var html = await PostAsync("/Customer/Create", CustomerControllerTestCaseSource.CreateFields());

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain($"id=\"toast-success\" value=\"{SuccessMessage}\""));
            Assert.That(customers.Items, Has.Count.EqualTo(1));
            Assert.That(customers.Items[0].Name, Is.EqualTo("Maria da Silva Souza"));
            Assert.That(customers.Items[0].Birth.ToDateTime(), Is.EqualTo(new DateTime(1990, 5, 20)));
            Assert.That(customers.Items[0].Active, Is.True);
            Assert.That(customers.Items[0].Gender, Is.EqualTo(Gender.Female));
            Assert.That(customers.Items[0].CashBalance, Is.EqualTo(10.5));
        }
    }

    [Test]
    [Description("Verifies that an invalid field is rejected by the server, with its message, and that nothing is sent to the API.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Create_InvalidField_ShouldReturnMessage))]
    public async Task Create_InvalidField_ShouldReturnMessage(string field, string value, string expectedMessage)
    {
        //Act
        var html = await PostAsync("/Customer/Create", CustomerControllerTestCaseSource.CreateFields(field, value));

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Match($"(?s)field-validation-error\"[^>]*data-valmsg-for=\"{field}\"[^>]*>{Regex.Escape(expectedMessage)}<"));
            Assert.That(customers.Items, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that a valid edition changes the customer in the API.")]
    public async Task Edit_ValidCustomer_ShouldUpdateInApi()
    {
        //Arrange
        var id = await InsertAsync();

        //Act
        var html = await PostAsync($"/Customer/Edit/{id}", CustomerControllerTestCaseSource.CreateFields());

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain($"id=\"toast-success\" value=\"{SuccessMessage}\""));
            Assert.That(customers.Items.Select(x => (x.Id, x.Name)), Is.EqualTo([(id, "Maria da Silva Souza")]));
        }
    }

    [Test]
    [Description("Verifies that an invalid edition is rejected by the server, and that the form keeps the address of the customer.")]
    public async Task Edit_InvalidField_ShouldReturnFormOfSameCustomer()
    {
        //Arrange
        var id = await InsertAsync();

        //Act
        var html = await PostAsync($"/Customer/Edit/{id}", CustomerControllerTestCaseSource.CreateFields("Name", "Short name"));

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain("Name must be at least 15 characters long."));
            Assert.That(html, Does.Contain($"action=\"/Customer/Edit/{id}\""));
            Assert.That(customers.Items[0].Name, Is.EqualTo("Existing Customer"));
        }
    }

    [Test]
    [Description("Verifies that a customer is deleted from the API.")]
    public async Task Delete_ExistingCustomer_ShouldDeleteFromApi()
    {
        //Arrange
        var id = await InsertAsync();

        //Act
        var html = await PostAsync($"/Customer/Delete/{id}", []);

        //Assert
        var customers = await ListAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain($"id=\"toast-success\" value=\"{SuccessMessage}\""));
            Assert.That(customers.Items, Is.Empty);
        }
    }

    [Test]
    [Description("Verifies that the pages of an unknown customer return to the list with a message.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Get_UnknownId_ShouldReturnListWithMessage))]
    public async Task Get_UnknownId_ShouldReturnListWithMessage(string url)
    {
        //Act
        var html = await _client.GetStringAsync(url);

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain($"id=\"toast-error\" value=\"{NotFoundMessage}\""));
            Assert.That(html, Does.Contain("No registered customer"));
        }
    }

    [Test]
    [Description("Verifies that changing an unknown customer returns to the list with the message of the API.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Post_UnknownId_ShouldReturnListWithMessage))]
    public async Task Post_UnknownId_ShouldReturnListWithMessage(string url)
    {
        //Act
        var html = await PostAsync(url, CustomerControllerTestCaseSource.CreateFields());

        //Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(html, Does.Contain($"id=\"toast-error\" value=\"{NotFoundMessage}\""));
            Assert.That(html, Does.Contain("No registered customer"));
        }
    }

    [Test]
    [Description("Verifies that a form without the antiforgery token is rejected.")]
    [TestCaseSource(typeof(CustomerControllerTestCaseSource), nameof(CustomerControllerTestCaseSource.Post_WithoutToken_ShouldReturnBadRequest))]
    public async Task Post_WithoutToken_ShouldReturnBadRequest(string url)
    {
        //Arrange
        using var content = new FormUrlEncodedContent(CustomerControllerTestCaseSource.CreateFields());

        //Act
        using var response = await _client.PostAsync(url, content);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    [Description("Verifies that the error page is displayed, without details, when the API is not available.")]
    public async Task Index_UnavailableApi_ShouldReturnErrorPage()
    {
        //Arrange
        await using var factory = new WebApplicationFactory<Program>();
        await using var app = ApplicationFactory.CreateApp(factory, () => new UnavailableHandler());
        using var client = app.CreateClient();

        //Act
        using var response = await client.GetAsync("/");

        //Assert
        var html = await response.Content.ReadAsStringAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.InternalServerError));
            Assert.That(html, Does.Contain("An error occurred while processing your request."));
            Assert.That(html, Does.Not.Contain(UnavailableHandler.Message));
        }
    }

    private async Task<ListResponse> ListAsync() => await _factory.Customers.ListAsync(new Empty());

    private async Task<long> InsertAsync()
    {
        await _factory.Customers.InsertAsync(new InsertRequest { Name = "Existing Customer", Birth = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc).ToTimestamp(), Gender = Gender.Female, CashBalance = 1 });
        return (await ListAsync()).Items.Single().Id;
    }

    private async Task<string> PostAsync(string url, Dictionary<string, string> fields)
    {
        var form = await _client.GetStringAsync("/Customer/Create");
        var token = Regex.Match(form, "name=\"__RequestVerificationToken\"[^>]* value=\"([^\"]+)\"").Groups[1].Value;
        using var content = new FormUrlEncodedContent(fields.Append(new("__RequestVerificationToken", token)));

        using var response = await _client.PostAsync(url, content);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file class UnavailableHandler : HttpMessageHandler
{
    public const string Message = "Details of the connection";

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => throw new HttpRequestException(Message);
}

file static class CustomerControllerTestCaseSource
{
    public static readonly object[] Index_WithoutCustomers_ShouldReturnPageWithEmptyList =
    [
        new object[] { "/" },
        new object[] { "/Customer" },
        new object[] { "/Customer/Index" }
    ];

    public static readonly object[] Create_InvalidField_ShouldReturnMessage =
    [
        new object[] { "Name", null, "Name is required." },
        new object[] { "Name", " ", "Name is required." },
        new object[] { "Name", "Short name", "Name must be at least 15 characters long." },
        new object[] { "Name", new string('a', 101), "Name must not exceed 100 characters." },
        new object[] { "Birth", null, "Birth date is required." },
        new object[] { "Birth", DateTime.Today.AddDays(2).ToString("yyyy-MM-dd"), "Birth date cannot be greater than today's date." },
        new object[] { "Gender", null, "Gender is required." },
        new object[] { "Gender", "0", "The value '0' is invalid." },
        new object[] { "Gender", "7", "The value '7' is invalid." },
        new object[] { "CashBalance", null, "Cash balance is required." },
        new object[] { "CashBalance", "NaN", "Cash balance is invalid." }
    ];

    public static readonly object[] Get_UnknownId_ShouldReturnListWithMessage =
    [
        new object[] { "/Customer/Details/99" },
        new object[] { "/Customer/Edit/99" },
        new object[] { "/Customer/Delete/99" },
        new object[] { "/Customer/Details/3000000000" }
    ];

    public static readonly object[] Post_UnknownId_ShouldReturnListWithMessage =
    [
        new object[] { "/Customer/Edit/99" },
        new object[] { "/Customer/Delete/99" }
    ];

    public static readonly object[] Post_WithoutToken_ShouldReturnBadRequest =
    [
        new object[] { "/Customer/Create" },
        new object[] { "/Customer/Edit/1" },
        new object[] { "/Customer/Delete/1" }
    ];

    public static Dictionary<string, string> CreateFields(string changedField = null, string value = null)
    {
        var fields = new Dictionary<string, string>
        {
            ["Name"] = "Maria da Silva Souza",
            ["Birth"] = "1990-05-20",
            ["Active"] = "true",
            ["Gender"] = "2",
            ["CashBalance"] = "10.5",
            ["__Invariant"] = "CashBalance"
        };

        if (changedField != null)
            fields[changedField] = value;

        if (value == null && changedField != null)
            fields.Remove(changedField);

        return fields;
    }
}
