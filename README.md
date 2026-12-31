<div align="center">

  # POC.Grpc

  An example of an ASP.NET Core MVC application that uses gRPC to communicate with an API.

  [![Build & Test](https://img.shields.io/github/actions/workflow/status/lsantoss/POC.Grpc/build_and_test.yml?branch=main&label=build%20%26%20test&logo=github&logoColor=white)](https://github.com/lsantoss/POC.Grpc/actions/workflows/build_and_test.yml)
  ![.NET](https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white)
  ![Language](https://img.shields.io/badge/language-C%23-239120?logo=csharp&logoColor=white)
  ![Type](https://img.shields.io/badge/type-Web%20Application-lightgrey)
  ![License](https://img.shields.io/badge/license-MIT-green)
</div>

---

## About

`POC.Grpc` is a proof of concept of **gRPC between two ASP.NET Core applications**. The browser accesses the MVC application, which calls the API with gRPC to read and change the data.

The registration of customers, which can be listed, inserted, edited and deleted, demonstrates how to:

- Define the service and its messages once, in a `.proto` file shared by the server and the client
- Generate the server and the client from this file during the build
- Register the client with dependency injection and use it in a controller
- Answer gRPC (HTTP/2) and HTTP/1.1 requests in the same API, each one on its own port
- Describe the API with gRPC reflection, so tools such as Postman and grpcurl find its methods without the `.proto` file

| Project | Content |
|---|---|
| `POC.Grpc.Api.Application` | gRPC server with reflection, plus Swagger and a health check on HTTP/1.1 |
| `POC.Grpc.App.Application` | MVC application, which is the gRPC client |
| `POC.Grpc.Client.Lib` | `.proto` file and the client generated from it |

The API uses gRPC without TLS. The customers are kept in its memory, so they are lost when it stops.

**References:**

- gRPC in ASP.NET Core: [Overview for gRPC on .NET](https://learn.microsoft.com/aspnet/core/grpc/)
- Client registration: [gRPC client factory integration](https://learn.microsoft.com/aspnet/core/grpc/clientfactory)
- Language of the `.proto` file: [Protocol Buffers](https://protobuf.dev/programming-guides/proto3/)

---

## Documentation

### Getting Started

How to run the published images or the source code, and how to run the tests: [Getting Started](docs/guides/getting-started.md)

### Dependencies

Full list of dependencies, and how to update the front-end libraries: [Dependencies](docs/guides/dependencies.md)
