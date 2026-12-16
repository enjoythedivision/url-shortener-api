# URL Shortener API

Create short links with an optional custom code and expiration time. The API uses ASP.NET Core on .NET 10, Entity Framework Core and SQL Server.

| Endpoint | What it does |
| --- | --- |
| [`POST /shorten`](#create-a-short-link) | Creates a short link and returns both URLs as JSON. |
| [`GET /{code}`](#follow-a-short-link) | Looks up the code and redirects the browser to the destination if the link is active. |

## Run locally

Install the .NET 10 SDK, SQL Server and the EF Core CLI (`dotnet-ef` 10.x). The default connection uses SQL Server LocalDB on Windows. To use another SQL Server instance, set the `ConnectionStrings__DefaultConnection` environment variable.

From the project directory, apply the migrations and start the API.

```sh
dotnet ef database update
dotnet run --launch-profile https
```

The examples below use `https://localhost:7210`. In Development, open [Scalar](https://localhost:7210/scalar/v1) to try the endpoints or view the [OpenAPI document](https://localhost:7210/openapi/v1.json).

## Create a short link

**`POST /shorten`** accepts a JSON body. Only `originalUrl` is required. Omit both optional fields to generate a six-character code for a link that never expires.

| Field | Required | Rules |
| --- | --- | --- |
| `originalUrl` | Yes | Destination URL, up to 2,048 characters. |
| `customCode` | No | 1–6 lowercase letters (`a-z`) or digits (`0-9`). Must be unique. |
| `expiresAt` | No | Future timestamp. Send UTC using the `Z` suffix. Omit or set to `null` for no expiration. |

### Example request

```http
POST /shorten HTTP/1.1
Host: localhost:7210
Content-Type: application/json

{
  "originalUrl": "https://example.com/articles/dotnet",
  "customCode": "net10",
  "expiresAt": "2030-01-01T00:00:00Z"
}
```

### Example response

```http
HTTP/1.1 201 Created
Location: https://localhost:7210/net10
Content-Type: application/json; charset=utf-8

{
  "originalUrl": "https://example.com/articles/dotnet",
  "shortUrl": "https://localhost:7210/net10"
}
```

Each successful request creates a new link. To create another link to the same destination, omit `customCode` or choose a different one. Expired codes remain reserved.

| Status | When it happens |
| --- | --- |
| `201 Created` | The link was saved. The `Location` header points to the new short URL. |
| `400 Bad Request` | The request fails validation, including an expiration time that has already passed. |
| `409 Conflict` | The requested custom code is already taken. |
| `429 Too Many Requests` | The client IP has used its 10 requests in the current one-minute window. |

## Follow a short link

**`GET /{code}`** takes the code from the URL path. No request body is needed. Open the `shortUrl` from the previous example in a browser to follow the redirect.

```http
GET /net10 HTTP/1.1
Host: localhost:7210
```

For an active link, the API returns the destination in the `Location` header. Browsers usually follow it automatically.

```http
HTTP/1.1 302 Found
Location: https://example.com/articles/dotnet
```

| Status | When it happens |
| --- | --- |
| `302 Found` | The link is active. The client can follow the destination in `Location`. |
| `404 Not Found` | No mapping exists for this code. |
| `410 Gone` | The mapping exists, but its expiration time has been reached. |

## Implementation notes

- **Code collisions.** SQL Server enforces a unique index on `Code`, even when requests arrive concurrently. For generated codes, the service makes up to three save attempts. A custom code collision returns `409` immediately.
- **Expiration.** The API checks expiration on each redirect. Keeping expired rows lets it distinguish expired links from unknown codes.
- **Rate limiting.** Only `POST /shorten` uses the fixed-window limiter. Each client IP gets 10 requests per minute per application instance. Excess requests are rejected immediately. Following a link does not consume this quota.
