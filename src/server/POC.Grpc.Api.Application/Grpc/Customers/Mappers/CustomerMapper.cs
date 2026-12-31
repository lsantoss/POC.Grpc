using POC.Grpc.Client.Lib.Protos.Customers.Services;

namespace POC.Grpc.Api.Application.Grpc.Customers.Mappers;

public static class CustomerMapper
{
    public static Customer ToCustomer(this InsertRequest request) => new()
    {
        Name = request.Name,
        Birth = request.Birth,
        Active = request.Active,
        Gender = request.Gender,
        CashBalance = request.CashBalance
    };

    public static Customer ToCustomer(this UpdateRequest request) => new()
    {
        Id = request.Id,
        Name = request.Name,
        Birth = request.Birth,
        Active = request.Active,
        Gender = request.Gender,
        CashBalance = request.CashBalance
    };
}
