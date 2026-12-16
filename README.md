**URL Shortener API**

A small learning project built with C#, ASP.NET Core, Entity Framework Core and SQL Server. It turns URLs into short links using six-character codes.

- `POST /shorten` creates a new link even for a previously shortened `originalUrl`. It returns `201` with both URLs or `409` if the requested `customCode` is already taken.
- `GET /{code}` redirects to the original URL, or returns `404` if the code is unknown.
- URLs are required and limited to 2048 characters. Code collisions during saving are retried up to three times.

To run locally:

- Install .NET 10 SDK, SQL Server and `dotnet-ef` 10.x.
- Set `ConnectionStrings:DefaultConnection` to your database. The default uses Windows LocalDB.
- Apply the committed migrations to create or update the database. From the project folder, run:

```bash
dotnet ef database update
dotnet run --launch-profile https
```

Example request:

```http
POST https://localhost:7210/shorten
Content-Type: application/json

{
  "originalUrl": "https://example.com/article"
}
```

Open the returned `shortUrl` to follow the redirect. More request examples are in `UrlShortenerApi.http`.
