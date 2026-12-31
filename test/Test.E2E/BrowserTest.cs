using Google.Protobuf.WellKnownTypes;
using Microsoft.Playwright;
using POC.Grpc.Client.Lib.Protos.Customers.Services;

namespace POC.Grpc.Test.E2E;

internal abstract class BrowserTest
{
    protected const string ExistingName = "Existing Customer";

    protected List<string> PageErrors { get; } = [];

    protected IPage Page { get; private set; }

    [SetUp]
    public async Task SetUp()
    {
        PageErrors.Clear();
        Page = await BrowserSetUp.Browser.NewPageAsync(new BrowserNewPageOptions { BaseURL = BrowserSetUp.BaseUrl });
        Page.SetDefaultTimeout(10_000);
        Page.PageError += (_, error) => PageErrors.Add(error);

        await DeleteCustomersAsync();
        await InsertCustomerAsync(ExistingName);
        await Page.GotoAsync("/");
    }

    [TearDown]
    public async Task TearDown()
    {
        await Page.CloseAsync();
        Assert.That(PageErrors, Is.Empty, "JavaScript errors in the page");
    }

    protected ILocator Button(string name) => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = name, Exact = true });

    protected ILocator Link(string name) => Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = name, Exact = true });

    protected static async Task InsertCustomerAsync(string name)
    {
        await BrowserSetUp.Customers.InsertAsync(new InsertRequest
        {
            Name = name,
            Birth = new DateTime(1990, 5, 20, 0, 0, 0, DateTimeKind.Utc).ToTimestamp(),
            Active = true,
            Gender = Gender.Female,
            CashBalance = 1234.5
        });
    }

    protected static async Task DeleteCustomersAsync()
    {
        var customers = await BrowserSetUp.Customers.ListAsync(new Empty());

        foreach (var customer in customers.Items)
            await BrowserSetUp.Customers.DeleteAsync(new DeleteRequest { Id = customer.Id });
    }
}
