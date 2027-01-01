# Getting Started

This guide walks you through running `POC.Grpc` and its tests.

The API and the MVC application run at the same time, and the MVC application calls the API with gRPC.

---

## Published images

Only requires Docker.

**1.** Create a network and start the API in it:

```powershell
docker network create poc-grpc
docker run -d --rm --pull always --name poc-grpc-api --network poc-grpc -p 5002:8090 ghcr.io/lsantoss/poc-grpc-api
```

**2.** Start the MVC application. Opens at http://localhost:5000:

```powershell
docker run --rm --pull always --network poc-grpc -p 5000:8080 -e GrpcApiUrl=http://poc-grpc-api:8080 ghcr.io/lsantoss/poc-grpc-app
```

**3.** After stopping it, stop the API and remove the network:

```powershell
docker stop poc-grpc-api
docker network rm poc-grpc
```

---

## Release files

Require the [ASP.NET Core Runtime 11](https://dotnet.microsoft.com/download/dotnet/11.0), already included in the .NET 11 SDK.

**1.** Download `POC.Grpc.Api.Application-{version}.zip` and `POC.Grpc.App.Application-{version}.zip` from the [latest release](https://github.com/lsantoss/POC.Grpc/releases/latest) and extract each one in its own folder.

**2.** Run in the folder of the API, which uses ports 8080 (gRPC) and 8090 (Swagger and health check):

```powershell
dotnet POC.Grpc.Api.Application.dll
```

**3.** Run in the folder of the MVC application, in another terminal. Opens at http://localhost:5000:

```powershell
dotnet POC.Grpc.App.Application.dll
```

To use other ports, set `HTTP1_PORT` and `HTTP2_PORT` in the API, and the gRPC address in `GrpcApiUrl` in the MVC application.

---

## Source code

### Prerequisites

- .NET 11 SDK
- Visual Studio or VS Code
- Docker, only for the `Docker` option
- Container Tools extension (`ms-azuretools.vscode-containers`), only for the `Docker` option in VS Code

### First run on a new machine

#### Windows

Trust the HTTPS development certificate and create the folder that Docker reads it from:

```powershell
dotnet dev-certs https --trust
New-Item -ItemType Directory -Force "$env:APPDATA\ASP.NET\Https"
```

#### Linux

Trust the HTTPS development certificate and create the folder that Docker reads it from. Depending on the distribution, the browser may still display a warning:

```bash
dotnet dev-certs https --trust
mkdir -p ~/.aspnet/https
```

### Running

Select one of the options in Visual Studio or VS Code. Both start the API and the MVC application together:

- Project: runs on the local machine
- Docker: runs in containers and requires Docker to be running

In Visual Studio, the options appear after enabling "Enable Multi-Project Launch Profiles" in Tools > Options > Preview Features.

| Application | Address |
|---|---|
| MVC application | https://localhost:5001 |
| API, Swagger and health check | http://localhost:5002 |
| API, gRPC | http://localhost:5003 |

The API has gRPC reflection: tools such as Postman and grpcurl list and call its methods at `localhost:5003`, without the `.proto` file. Swagger does not list them.

The `tools/postman` folder has a Postman environment with the addresses of the API and a collection with the health check.

---

## Testing

**1.** Build the solution and install the browser used by the E2E tests, once per machine and again when the `Microsoft.Playwright` package is updated:

```powershell
dotnet build
powershell -ExecutionPolicy Bypass -File test/Test.E2E/bin/Debug/net11.0/playwright.ps1 install --only-shell chromium
```

On Linux, which has no `powershell`, replace the second command with the installer used by the script. It also installs the packages that the browser needs:

```bash
cd test/Test.E2E/bin/Debug/net11.0/.playwright
./node/linux-x64/node package/cli.js install --with-deps --only-shell chromium
cd -
```

**2.** Run the unit, integration and E2E tests:

```powershell
dotnet test
```
