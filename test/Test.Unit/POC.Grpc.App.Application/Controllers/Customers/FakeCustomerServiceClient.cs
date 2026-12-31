using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using POC.Grpc.Client.Lib.Protos.Customers.Services;
using static POC.Grpc.Client.Lib.Protos.Customers.Services.CustomerService;

namespace POC.Grpc.Test.Unit.POC.Grpc.App.Application.Controllers.Customers;

// Replaces the API: keeps the request and returns the response defined by the test.
internal class FakeCustomerServiceClient : CustomerServiceClient
{
    public object Request { get; private set; }

    public object Response { get; set; }

    public override AsyncUnaryCall<GetResponse> GetAsync(GetRequest request, CallOptions options) => Call<GetResponse>(request);

    public override AsyncUnaryCall<ListResponse> ListAsync(Empty request, CallOptions options) => Call<ListResponse>(request);

    public override AsyncUnaryCall<OperationResultResponse> InsertAsync(InsertRequest request, CallOptions options) => Call<OperationResultResponse>(request);

    public override AsyncUnaryCall<OperationResultResponse> UpdateAsync(UpdateRequest request, CallOptions options) => Call<OperationResultResponse>(request);

    public override AsyncUnaryCall<OperationResultResponse> DeleteAsync(DeleteRequest request, CallOptions options) => Call<OperationResultResponse>(request);

    private AsyncUnaryCall<T> Call<T>(object request)
    {
        Request = request;
        return new AsyncUnaryCall<T>(Task.FromResult((T)Response), Task.FromResult(new Metadata()), () => Status.DefaultSuccess, () => [], () => { });
    }
}
