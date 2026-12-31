using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using POC.Grpc.App.Application.Controllers.Customers.Mappers;
using POC.Grpc.App.Application.Models.Customers;
using POC.Grpc.Client.Lib.Protos.Customers.Services;
using static POC.Grpc.Client.Lib.Protos.Customers.Services.CustomerService;

namespace POC.Grpc.App.Application.Controllers.Customers;

public class CustomerController : Controller
{
    private readonly CustomerServiceClient _customerServiceClient;

    public CustomerController(CustomerServiceClient customerServiceClient)
    {
        _customerServiceClient = customerServiceClient;
    }

    [HttpGet]
    public async Task<ActionResult> Index()
    {
        var response = await _customerServiceClient.ListAsync(new Empty());
        return View(response.Items.Select(x => x.ToViewModel()).ToList());
    }

    [HttpGet]
    public Task<ActionResult> Details(long id) => ViewCustomerAsync(id);

    [HttpGet]
    public ActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Create(CustomerViewModel formData)
    {
        ModelState.Remove(nameof(CustomerViewModel.Id));

        if (!ModelState.IsValid)
            return View(formData);

        var request = formData.ToInsertRequest();
        var response = await _customerServiceClient.InsertAsync(request);

        return RedirectToIndex(response.Success, response.Reasons);
    }

    [HttpGet]
    public Task<ActionResult> Edit(long id) => ViewCustomerAsync(id);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Edit(CustomerViewModel formData)
    {
        if (!ModelState.IsValid)
            return View(formData);

        var request = formData.ToUpdateRequest();
        var response = await _customerServiceClient.UpdateAsync(request);

        return RedirectToIndex(response.Success, response.Reasons);
    }

    [HttpGet]
    public Task<ActionResult> Delete(long id) => ViewCustomerAsync(id);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<ActionResult> Delete(CustomerViewModel formData)
    {
        var request = formData.ToDeleteRequest();
        var response = await _customerServiceClient.DeleteAsync(request);

        return RedirectToIndex(response.Success, response.Reasons);
    }

    private async Task<ActionResult> ViewCustomerAsync(long id)
    {
        var request = new GetRequest { Id = id };
        var response = await _customerServiceClient.GetAsync(request);

        if (response.Customer == null)
            return RedirectToIndex(false, "Customer not found.");

        return View(response.Customer.ToViewModel());
    }

    private RedirectToActionResult RedirectToIndex(bool success, params IEnumerable<string> messages)
    {
        TempData[success ? "toast-success" : "toast-error"] = string.Join('\n', messages);
        return RedirectToAction("Index");
    }
}
