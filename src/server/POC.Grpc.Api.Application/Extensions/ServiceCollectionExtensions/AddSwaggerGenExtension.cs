using Microsoft.OpenApi;

namespace POC.Grpc.Api.Application.Extensions.ServiceCollectionExtensions;

public static class AddSwaggerGenExtension
{
    public static IServiceCollection AddSwaggerGen(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "POC.Grpc.Api.Application",
                Description = "The services of this API are gRPC, which Swagger does not list. To explore them, use gRPC reflection at the gRPC port, with Postman or grpcurl."
            });
        });

        return services;
    }
}