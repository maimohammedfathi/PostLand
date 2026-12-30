# PostLand API

A blog posts REST API built with ASP.NET Core to practise **Clean Architecture** and **CQRS**. Each request is a command or a query with its own handler, sent through MediatR.

**Stack:** .NET 10, ASP.NET Core Web API, EF Core, SQL Server, MediatR, FluentValidation, Swagger

## Features

- Create, read, list, update and delete posts, each in a category
- Input validation with clear error messages
- Consistent `400` and `404` responses in the Problem Details format
- EF Core migrations with sample categories and a sample post

## API

| Method | Endpoint | Description | Success |
|---|---|---|---|
| `GET` | `/api/Post/all` | List all posts | 200 |
| `GET` | `/api/Post/{id}` | Get one post | 200 |
| `POST` | `/api/Post` | Create a post and return its ID | 200 |
| `PUT` | `/api/Post` | Update a post (the ID goes in the body) | 204 |
| `DELETE` | `/api/Post/{id}` | Delete a post | 204 |

Example body for `POST /api/Post`, using a category from the sample data:

```json
{
  "title": "My first post",
  "imageUrl": "https://example.com/image.jpg",
  "content": "Hello from PostLand",
  "categoryId": "b0788d2f-8003-43c1-92a4-edc76a7c5dde"
}
```

## Architecture

```
PostLand.Domain/
  PostLand.Domain/           Entities: Post and Category
  PostLand.Application/      Commands, queries, handlers, validators and interfaces
  PostLand.Infrastructure/   EF Core DbContext, repositories, unit of work, migrations, sample data
  PostLandAPI/               Controllers, dependency injection and error handling
```

Dependencies point inwards: the domain layer references no other layer, and the application layer defines the interfaces that the infrastructure layer implements.

| Pattern | Where |
|---|---|
| CQRS | Commands change data and queries read it, each with a separate handler |
| Mediator | The controller only sends requests through `IMediator` |
| Repository | `IGRepository<T>` and `IPostRepository` |
| Unit of Work | `IUnitOfWork` saves all changes of a command in one transaction |

## Run it locally

You need the .NET 10 SDK and SQL Server. The default connection string in `PostLand.Domain/PostLandAPI/appsettings.json` uses a local SQL Server with Windows authentication.

```bash
git clone https://github.com/maimohammedfathi/PostLand.git
cd PostLand/PostLand.Domain
dotnet tool install --global dotnet-ef
dotnet ef database update --project PostLand.Infrastructure --startup-project PostLandAPI
dotnet run --project PostLandAPI
```

Then open http://localhost:5175/swagger to try the endpoints.

## Possible improvements

- Automated tests
- Paging and filtering for the list endpoint
- Endpoints for managing categories
- Authentication
