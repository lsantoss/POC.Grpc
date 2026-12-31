using POC.Grpc.Api.Application.Extensions.ServiceCollectionExtensions;
using POC.Grpc.Api.Application.Extensions.WebApplicationBuilderExtensions;

var builder = WebApplication.CreateBuilder(args);
builder.UseKestrel();
builder.Services.AddSwaggerGen();
builder.Services.AddGrpc();
builder.Services.AddGrpcReflection();
builder.Services.AddHealthChecks();
builder.Services.AddControllers();

var app = builder.Build();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();
app.MapGrpcServices();
app.Run();