# Without USER, because the debugger runs this stage and needs root to read the user secrets of a Linux host.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8090

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "./"]
COPY ["src/server/POC.Grpc.Api.Application/POC.Grpc.Api.Application.csproj", "src/server/POC.Grpc.Api.Application/"]
RUN dotnet restore "./src/server/POC.Grpc.Api.Application/POC.Grpc.Api.Application.csproj"
COPY . .
WORKDIR "/src/src/server/POC.Grpc.Api.Application"
RUN dotnet build "./POC.Grpc.Api.Application.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./POC.Grpc.Api.Application.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER app
ENTRYPOINT ["dotnet", "POC.Grpc.Api.Application.dll"]
