using Google.Protobuf.WellKnownTypes;
using POC.Grpc.App.Application.Models.Customers;
using POC.Grpc.Client.Lib.Protos.Customers.Services;
using ApiGender = POC.Grpc.Client.Lib.Protos.Customers.Services.Gender;
using Gender = POC.Grpc.App.Application.Enums.Gender;

namespace POC.Grpc.App.Application.Controllers.Customers.Mappers;

public static class CustomerMapper
{
    public static InsertRequest ToInsertRequest(this CustomerViewModel viewModel) => new()
    {
        Name = viewModel.Name,
        Birth = ToTimestamp(viewModel.Birth.Value),
        Active = viewModel.Active,
        Gender = (ApiGender)viewModel.Gender.Value,
        CashBalance = viewModel.CashBalance.Value
    };

    public static UpdateRequest ToUpdateRequest(this CustomerViewModel viewModel) => new()
    {
        Id = viewModel.Id,
        Name = viewModel.Name,
        Birth = ToTimestamp(viewModel.Birth.Value),
        Active = viewModel.Active,
        Gender = (ApiGender)viewModel.Gender.Value,
        CashBalance = viewModel.CashBalance.Value
    };

    public static DeleteRequest ToDeleteRequest(this CustomerViewModel viewModel) => new() { Id = viewModel.Id };

    public static CustomerViewModel ToViewModel(this Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Birth = customer.Birth?.ToDateTime(),
        Active = customer.Active,
        Gender = (Gender)customer.Gender,
        CashBalance = customer.CashBalance
    };

    private static Timestamp ToTimestamp(DateTime date) => DateTime.SpecifyKind(date, DateTimeKind.Utc).ToTimestamp();
}
