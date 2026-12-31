using Microsoft.Playwright;
using System.Text.RegularExpressions;
using static Microsoft.Playwright.Assertions;

namespace POC.Grpc.Test.E2E.Customers;

[TestFixture]
[Category("E2E")]
internal class CustomerPageTest : BrowserTest
{
    private const string SuccessMessage = "Operation completed successfully";
    private const string NotFoundMessage = "Customer not found.";

    [Test]
    [Description("Verifies that a customer is inserted and displayed in the list with the typed data.")]
    public async Task Create_ValidFields_ShouldDisplayInList()
    {
        //Arrange
        await OpenCreateAsync();
        await FillFormAsync("Maria da Silva Souza");

        //Act
        await Button("Create").ClickAsync();

        //Assert
        await ExpectMessageAsync(SuccessMessage);
        await Expect(Rows).ToHaveCountAsync(2);
        await Expect(Cells(Rows.Nth(1)).Nth(1)).ToHaveTextAsync("Maria da Silva Souza");
        await Expect(Cells(Rows.Nth(1)).Nth(2)).ToHaveTextAsync(new DateTime(2000, 1, 2).ToString("d"));
        await Expect(Cells(Rows.Nth(1)).Nth(3)).ToHaveTextAsync("Male");
        await Expect(Cells(Rows.Nth(1)).Nth(4)).ToHaveTextAsync(10.5.ToString("N2"));
        await Expect(Rows.Nth(1).GetByRole(AriaRole.Checkbox)).ToBeCheckedAsync();
    }

    [Test]
    [Description("Verifies that a customer in debt is inserted and displayed in the list with the negative balance.")]
    public async Task Create_NegativeCashBalance_ShouldDisplayInList()
    {
        //Arrange
        await OpenCreateAsync();
        await FillFormAsync("Maria da Silva Souza");
        await Page.Locator("#CashBalance").FillAsync("-10.5");

        //Act
        await Button("Create").ClickAsync();

        //Assert
        await ExpectMessageAsync(SuccessMessage);
        await Expect(Cells(Rows.Nth(1)).Nth(4)).ToHaveTextAsync((-10.5).ToString("N2"));
    }

    [Test]
    [Description("Verifies that a name with HTML is displayed as text.")]
    public async Task Create_NameWithHtml_ShouldDisplayAsText()
    {
        //Arrange
        await OpenCreateAsync();
        await FillFormAsync("<b>Maria da Silva</b>");

        //Act
        await Button("Create").ClickAsync();

        //Assert
        await Expect(Cells(Rows.Nth(1)).Nth(1)).ToHaveTextAsync("<b>Maria da Silva</b>");
        await Expect(Rows.Nth(1).Locator("b")).ToHaveCountAsync(0);
    }

    [Test]
    [Description("Verifies that the details page displays the data of the customer.")]
    public async Task Details_ExistingCustomer_ShouldDisplayData()
    {
        //Act
        await Link("Details").ClickAsync();

        //Assert
        var values = Page.Locator("dd");
        await Expect(values.Nth(1)).ToHaveTextAsync(ExistingName);
        await Expect(values.Nth(2)).ToHaveTextAsync(new DateTime(1990, 5, 20).ToString("d"));
        await Expect(values.Nth(3)).ToHaveTextAsync("Female");
        await Expect(values.Nth(4)).ToHaveTextAsync(1234.5.ToString("N2"));
        await Expect(values.Nth(5).GetByRole(AriaRole.Checkbox)).ToBeCheckedAsync();
    }

    [Test]
    [Description("Verifies that the details page opens the edition of the same customer.")]
    public async Task Details_Edit_ShouldOpenSameCustomer()
    {
        //Arrange
        await Link("Details").ClickAsync();

        //Act
        await Link("Edit").ClickAsync();

        //Assert
        await Expect(Page.Locator("#Name")).ToHaveValueAsync(ExistingName);
    }

    [Test]
    [Description("Verifies that the edition is opened with the data of the customer.")]
    public async Task Edit_ExistingCustomer_ShouldFillForm()
    {
        //Act
        await Link("Edit").ClickAsync();

        //Assert
        await Expect(Page.Locator("#Name")).ToHaveValueAsync(ExistingName);
        await Expect(Page.Locator("#Birth")).ToHaveValueAsync("1990-05-20");
        await Expect(Page.Locator("#Gender")).ToHaveValueAsync("2");
        await Expect(Page.Locator("#CashBalance")).ToHaveValueAsync("1234.5");
        await Expect(Page.Locator("#Active")).ToBeCheckedAsync();
    }

    [Test]
    [Description("Verifies that an edited customer is displayed in the list with the new data, without a new record.")]
    public async Task Edit_ValidFields_ShouldUpdateList()
    {
        //Arrange
        await Link("Edit").ClickAsync();
        await FillFormAsync("Maria da Silva Souza");

        //Act
        await Button("Edit").ClickAsync();

        //Assert
        await ExpectMessageAsync(SuccessMessage);
        await Expect(Rows).ToHaveCountAsync(1);
        await Expect(Cells(Rows.First).Nth(1)).ToHaveTextAsync("Maria da Silva Souza");
        await Expect(Cells(Rows.First).Nth(3)).ToHaveTextAsync("Male");
        await Expect(Cells(Rows.First).Nth(4)).ToHaveTextAsync(10.5.ToString("N2"));
    }

    [Test]
    [Description("Verifies that a deleted customer is removed from the list.")]
    public async Task Delete_ExistingCustomer_ShouldRemoveFromList()
    {
        //Arrange
        await Link("Delete").ClickAsync();
        await Expect(Page.Locator("dd").Nth(1)).ToHaveTextAsync(ExistingName);

        //Act
        await Button("Delete").ClickAsync();

        //Assert
        await ExpectMessageAsync(SuccessMessage);
        await Expect(Rows).ToHaveTextAsync([new Regex("No registered customer")]);
    }

    [Test]
    [Description("Verifies that submitting an empty form displays all the messages together, in the order of the fields, marks the fields, keeps their positions and sends nothing.")]
    public async Task Create_WithoutFields_ShouldDisplayMessages()
    {
        //Arrange
        await OpenCreateAsync();
        var positions = await GetPositionsAsync();
        var requests = new List<string>();
        Page.Request += (_, request) => requests.Add(request.Method);

        //Act
        await Button("Create").ClickAsync();

        //Assert
        await Expect(Messages).ToHaveTextAsync(["Name is required.", "Birth date is required.", "Gender is required.", "Cash balance is required."]);
        await Expect(Toasts).ToHaveCountAsync(1);
        await Expect(InvalidFields).ToHaveCountAsync(4);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await GetPositionsAsync(), Is.EqualTo(positions));
            Assert.That(requests, Does.Not.Contain("POST"));
        }
    }

    [Test]
    [Description("Verifies that one invalid field displays only its message and marks only that field.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.Create_InvalidField_ShouldDisplayMessage))]
    public async Task Create_InvalidField_ShouldDisplayMessage(string field, string value, string expectedMessage)
    {
        //Arrange
        await OpenCreateAsync();
        await FillFormAsync("Maria da Silva Souza");
        await Page.Locator($"#{field}").FillAsync(value);

        //Act
        await Button("Create").ClickAsync();

        //Assert
        await Expect(Messages).ToHaveTextAsync([expectedMessage]);
        await Expect(InvalidFields).ToHaveCountAsync(1);
        await Expect(InvalidFields).ToHaveAttributeAsync("id", field);
    }

    [Test]
    [Description("Verifies that the name field does not accept more characters than the server.")]
    public async Task Create_LongName_ShouldBeLimited()
    {
        //Arrange
        await OpenCreateAsync();

        //Act
        await Page.Locator("#Name").FillAsync(new string('a', 101));

        //Assert
        await Expect(Page.Locator("#Name")).ToHaveValueAsync(new string('a', 100));
    }

    [Test]
    [Description("Verifies that a new attempt replaces the messages of the previous one.")]
    public async Task Create_InvalidTwice_ShouldReplaceMessages()
    {
        //Arrange
        await OpenCreateAsync();
        await Button("Create").ClickAsync();
        await Expect(Messages).ToHaveCountAsync(4);
        await FillFormAsync("Short name");

        //Act
        await Button("Create").ClickAsync();

        //Assert
        await Expect(Messages).ToHaveTextAsync(["Name must be at least 15 characters long."]);
        await Expect(Toasts).ToHaveCountAsync(1);
    }

    [Test]
    [Description("Verifies that a corrected date or list is unmarked as soon as it is changed, without leaving the field.")]
    public async Task Create_CorrectedField_ShouldUnmark()
    {
        //Arrange
        await OpenCreateAsync();
        await Button("Create").ClickAsync();
        await Expect(InvalidFields).ToHaveCountAsync(4);

        //Act
        await Page.Locator("#Birth").FillAsync("2000-01-02");
        await Page.Locator("#Gender").SelectOptionAsync("Male");

        //Assert
        await Expect(InvalidFields).ToHaveCountAsync(2);
        await Expect(Page.Locator("#Birth")).Not.ToContainClassAsync("input-validation-error");
        await Expect(Page.Locator("#Gender")).Not.ToContainClassAsync("input-validation-error");
    }

    [Test]
    [Description("Verifies that the errors found only by the server are displayed in the same way, without losing the typed data.")]
    public async Task Create_RejectedByServer_ShouldKeepData()
    {
        //Arrange
        await OpenCreateAsync();
        var positions = await GetPositionsAsync();
        await FillFormAsync("Short name");

        //Act
        await Page.Locator("form").EvaluateAsync("x => x.submit()");

        //Assert
        await Expect(Messages).ToHaveTextAsync(["Name must be at least 15 characters long."]);
        await Expect(InvalidFields).ToHaveCountAsync(1);
        await Expect(Page.Locator("#Name")).ToHaveValueAsync("Short name");
        await Expect(Page.Locator("#Birth")).ToHaveValueAsync("2000-01-02");
        await Expect(Page.Locator("#Gender")).ToHaveValueAsync("1");
        await Expect(Page.Locator("#CashBalance")).ToHaveValueAsync("10.5");
        await Expect(Page.Locator("#Active")).ToBeCheckedAsync();
        Assert.That(await GetPositionsAsync(), Is.EqualTo(positions));
    }

    [Test]
    [Description("Verifies that an edition rejected by the server can be corrected and is saved in the same customer.")]
    public async Task Edit_CorrectedAfterServerError_ShouldUpdateSameCustomer()
    {
        //Arrange
        await Link("Edit").ClickAsync();
        await FillFormAsync("Short name");
        await Page.Locator("form").EvaluateAsync("x => x.submit()");
        await Expect(Messages).ToHaveTextAsync(["Name must be at least 15 characters long."]);

        //Act
        await Page.Locator("#Name").FillAsync("Maria da Silva Souza");
        await Button("Edit").ClickAsync();

        //Assert
        await ExpectMessageAsync(SuccessMessage);
        await Expect(Rows).ToHaveCountAsync(1);
        await Expect(Cells(Rows.First).Nth(1)).ToHaveTextAsync("Maria da Silva Souza");
    }

    [Test]
    [Description("Verifies that opening a customer already deleted by someone else returns to the updated list with a message.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.Open_DeletedCustomer_ShouldDisplayMessage))]
    public async Task Open_DeletedCustomer_ShouldDisplayMessage(string link)
    {
        //Arrange
        await DeleteCustomersAsync();

        //Act
        await Link(link).ClickAsync();

        //Assert
        await ExpectMessageAsync(NotFoundMessage);
        await Expect(Rows).ToHaveTextAsync([new Regex("No registered customer")]);
    }

    [Test]
    [Description("Verifies that saving or deleting a customer already deleted by someone else returns to the updated list with a message.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.Submit_DeletedCustomer_ShouldDisplayMessage))]
    public async Task Submit_DeletedCustomer_ShouldDisplayMessage(string action)
    {
        //Arrange
        await Link(action).ClickAsync();
        await Expect(Button(action)).ToBeVisibleAsync();
        await DeleteCustomersAsync();

        //Act
        await Button(action).ClickAsync();

        //Assert
        await ExpectMessageAsync(NotFoundMessage);
        await Expect(Rows).ToHaveTextAsync([new Regex("No registered customer")]);
    }

    [Test]
    [Description("Verifies that the back button of each page returns to the list without changing the customers.")]
    [TestCaseSource(typeof(CustomerPageTestCaseSource), nameof(CustomerPageTestCaseSource.Back_EachPage_ShouldReturnToList))]
    public async Task Back_EachPage_ShouldReturnToList(string link)
    {
        //Arrange
        await Link(link).ClickAsync();

        //Act
        await Link("Back to List").ClickAsync();

        //Assert
        await Expect(Link("Create New")).ToBeVisibleAsync();
        await Expect(Rows).ToHaveCountAsync(1);
        await Expect(Rows.First).ToContainTextAsync(ExistingName);
    }

    private ILocator Rows => Page.Locator("tbody tr");

    private ILocator Toasts => Page.Locator("#toast-container .toast");

    private ILocator Messages => Page.Locator("#toast-container .toast-message");

    private ILocator InvalidFields => Page.Locator(".form-control.input-validation-error");

    private Task<double[]> GetPositionsAsync() => Page.EvaluateAsync<double[]>("() => [...document.querySelectorAll('main .form-control, main .btn')].map(x => x.getBoundingClientRect().top + window.scrollY)");

    private static ILocator Cells(ILocator row) => row.Locator("td");

    private Task ExpectMessageAsync(string message) => Expect(Messages).ToHaveTextAsync([message]);

    private async Task OpenCreateAsync()
    {
        await Link("Create New").ClickAsync();
        await Expect(Button("Create")).ToBeVisibleAsync();
    }

    private async Task FillFormAsync(string name)
    {
        await Page.Locator("#Name").FillAsync(name);
        await Page.Locator("#Birth").FillAsync("2000-01-02");
        await Page.Locator("#Gender").SelectOptionAsync("Male");
        await Page.Locator("#CashBalance").FillAsync("10.5");
        await Page.Locator("#Active").CheckAsync();
    }
}

//==================================================================================================================================
//========================================================= TestCaseSource =========================================================
//==================================================================================================================================

file static class CustomerPageTestCaseSource
{
    public static readonly object[] Create_InvalidField_ShouldDisplayMessage =
    [
        new object[] { "Name", " ", "Name is required." },
        new object[] { "Name", "Short name", "Name must be at least 15 characters long." },
        new object[] { "Birth", string.Empty, "Birth date is required." },
        new object[] { "Birth", DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"), "Birth date cannot be greater than today's date." },
        new object[] { "CashBalance", string.Empty, "Cash balance is required." }
    ];

    public static readonly object[] Open_DeletedCustomer_ShouldDisplayMessage =
    [
        new object[] { "Details" },
        new object[] { "Edit" },
        new object[] { "Delete" }
    ];

    public static readonly object[] Submit_DeletedCustomer_ShouldDisplayMessage =
    [
        new object[] { "Edit" },
        new object[] { "Delete" }
    ];

    public static readonly object[] Back_EachPage_ShouldReturnToList =
    [
        new object[] { "Create New" },
        new object[] { "Details" },
        new object[] { "Edit" },
        new object[] { "Delete" }
    ];
}
