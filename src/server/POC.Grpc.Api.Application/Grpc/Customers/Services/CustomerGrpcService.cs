using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using POC.Grpc.Api.Application.Grpc.Customers.Mappers;
using POC.Grpc.Api.Application.Grpc.Customers.Validators;
using POC.Grpc.Client.Lib.Protos.Customers.Services;
using static POC.Grpc.Client.Lib.Protos.Customers.Services.CustomerService;

namespace POC.Grpc.Api.Application.Grpc.Customers.Services;

public class CustomerGrpcService : CustomerServiceBase
{
    private static readonly RepeatedField<Customer> _customers = [];

    public override Task<GetResponse> Get(GetRequest request, ServerCallContext context)
    {
        var customer = _customers.FirstOrDefault(x => x.Id == request.Id);
        var response = new GetResponse() { Customer = customer };
        return Task.FromResult(response);
    }

    public override Task<ListResponse> List(Empty request, ServerCallContext context)
    {
        var response = new ListResponse();
        response.Items.AddRange(_customers);
        return Task.FromResult(response);
    }

    public override Task<OperationResultResponse> Insert(InsertRequest request, ServerCallContext context)
    {
        var customer = request.ToCustomer();
        var errors = customer.Validate();

        if (errors.Count > 0)
            return Failure(errors);

        customer.Id = _customers.Count == 0 ? 1 : _customers.Max(x => x.Id) + 1;
        _customers.Add(customer);

        return Success();
    }

    public override Task<OperationResultResponse> Update(UpdateRequest request, ServerCallContext context)
    {
        var customer = _customers.FirstOrDefault(x => x.Id == request.Id);

        if (customer == null)
            return Failure("Customer not found.");

        var updatedCustomer = request.ToCustomer();
        var errors = updatedCustomer.Validate();

        if (errors.Count > 0)
            return Failure(errors);

        _customers[_customers.IndexOf(customer)] = updatedCustomer;

        return Success();
    }

    public override Task<OperationResultResponse> Delete(DeleteRequest request, ServerCallContext context)
    {
        var customer = _customers.FirstOrDefault(x => x.Id == request.Id);

        if (customer == null)
            return Failure("Customer not found.");

        _customers.Remove(customer);

        return Success();
    }

    private static Task<OperationResultResponse> Success() => Task.FromResult(new OperationResultResponse
    {
        Success = true,
        Reasons = { "Operation completed successfully" }
    });

    private static Task<OperationResultResponse> Failure(params IEnumerable<string> reasons) => Task.FromResult(new OperationResultResponse
    {
        Success = false,
        Reasons = { reasons }
    });
}
