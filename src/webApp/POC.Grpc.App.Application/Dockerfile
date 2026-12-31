FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "./"]
COPY ["src/webApp/POC.Grpc.App.Application/POC.Grpc.App.Application.csproj", "src/webApp/POC.Grpc.App.Application/"]
COPY ["src/server/POC.Grpc.Client.Lib/POC.Grpc.Client.Lib.csproj", "src/server/POC.Grpc.Client.Lib/"]
RUN dotnet restore "./src/webApp/POC.Grpc.App.Application/POC.Grpc.App.Application.csproj" -p:Configuration=$BUILD_CONFIGURATION
COPY . .
WORKDIR "/src/src/webApp/POC.Grpc.App.Application"
RUN dotnet build "./POC.Grpc.App.Application.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./POC.Grpc.App.Application.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "POC.Grpc.App.Application.dll"]
