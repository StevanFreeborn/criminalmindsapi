# criminalmindsapi

An API and reference site for data about the Criminal Minds TV show. The API is built with
ASP.NET Core minimal APIs, Entity Framework Core, and SQLite. The React single-page application is
built with Vite and served by the same ASP.NET Core process, so production runs as one small
container behind nginx.

- Site: <https://criminalmindsapi.stevanfreeborn.com>
- API documentation (Scalar): <https://criminalmindsapi.stevanfreeborn.com/docs>
- OpenAPI document: <https://criminalmindsapi.stevanfreeborn.com/openapi/v1.json>

## Endpoints

| Endpoint                     | Description                                                                                |
| ---------------------------- | ------------------------------------------------------------------------------------------ |
| `GET /api/characters`        | Characters, with optional `name`, `actorName`, and `season` filters                        |
| `GET /api/characters/{id}`   | A single character by GUID                                                                 |
| `GET /api/episodes`          | Episodes, with optional season, date, title, summary, director, writer, and viewer filters |
| `GET /api/episodes/{number}` | A single episode by its number in the series                                               |
| `GET /api/quotes`            | Quotes, with optional season, episode, text, source, and narrator filters                  |
| `GET /api/quotes/{id}`       | A single quote by GUID                                                                     |
| `GET /api/seasons`           | Seasons in order                                                                           |
| `GET /api/seasons/{number}`  | A single season by number                                                                  |
| `GET /health`                | Liveness and database connectivity                                                         |

API requests may include `x-api-version: 1` (or `1.0`). Responses report the supported version in
`api-supported-versions`. Requests are limited to 10,000 per IP address per day; the response
headers `X-Rate-Limit-Limit`, `X-Rate-Limit-Remaining`, and `X-Rate-Limit-Reset` describe the current
window. Exceeding it returns `429 Too Many Requests` with a `Retry-After` header.

## Tech stack

- **Backend:** .NET 11, ASP.NET Core minimal APIs, Entity Framework Core 11, SQLite, Scalar
- **Frontend:** React 19, TypeScript, Vite 7, React Router 7, Bootstrap
- **Testing:** xunit v3, AwesomeAssertions, Microsoft.AspNetCore.Mvc.Testing, Playwright, Vitest,
  React Testing Library
- **Deployment:** .NET SDK container publishing, Docker Hub, GitHub Actions, nginx with TLS

## Repository layout

```text
src/CriminalMinds.Api        ASP.NET Core API, EF Core data layer, and hosted SPA
src/CriminalMinds.Client     React/Vite client
tests/CriminalMinds.Api.Tests
tests/CriminalMinds.E2E.Tests
deploy/nginx                 nginx reverse-proxy configuration
```

The client builds into `src/CriminalMinds.Api/wwwroot` and is served by the API. API routes take
precedence; unknown non-API routes fall back to `index.html` for client-side routing.

## Local development

Prerequisites: .NET SDK 11 and Node.js 24.

```bash
# Terminal 1 - API on http://localhost:5180
dotnet run --project src/CriminalMinds.Api

# Terminal 2 - Vite dev server on http://localhost:5173 with /api proxied to the API
cd src/CriminalMinds.Client
npm install
npm run dev
```

The database is created and seeded automatically on first run at
`src/CriminalMinds.Api/data/criminalminds.db`. To rebuild it from the embedded seed data:

```bash
dotnet run --project src/CriminalMinds.Api -- seed
```

When the client is served by the API (after `npm run build`), open <http://localhost:5180>;
Scalar docs are at <http://localhost:5180/docs>.

## Tests

```bash
# Backend unit and integration tests
dotnet test tests/CriminalMinds.Api.Tests

# Frontend tests with 100% coverage thresholds
cd src/CriminalMinds.Client
npm run test:coverage

# End-to-end tests (requires the client to be built into wwwroot)
npm run build
cd ../..
dotnet test tests/CriminalMinds.E2E.Tests
```

To run Playwright locally the first time:

```bash
pwsh tests/CriminalMinds.E2E.Tests/bin/Debug/net11.0/playwright.ps1 install chromium
```

## Formatting and linting

`dotnet format` formats the C# code. Client formatting and linting are run separately with npm:

```bash
dotnet format CriminalMinds.slnx
cd src/CriminalMinds.Client
npm run lint:fix
npm run format
```

This expects the .NET solution to be restored and the client dependencies to be installed:

```bash
dotnet restore CriminalMinds.slnx
cd src/CriminalMinds.Client && npm ci
```

CI verifies both sides and fails if the working tree changes:

```bash
dotnet format CriminalMinds.slnx
cd src/CriminalMinds.Client
npm run format:check
npm run lint
cd ../..
git diff --exit-code
```

The client scripts are also available directly:

```bash
cd src/CriminalMinds.Client
npm run lint
npm run lint:fix
npm run format
npm run format:check
```

## Container

The image is produced by the .NET SDK using the chiseled ASP.NET runtime image and runs as the
non-root `app` user on port 8080. The deploy workflow publishes a multi-arch manifest for
`linux-x64` and `linux-arm64`. Build the client first, then publish the container locally:

```bash
cd src/CriminalMinds.Client
npm ci
npm run build
cd ../..
dotnet publish src/CriminalMinds.Api/CriminalMinds.Api.csproj \
  -c Release \
  -t:PublishContainer \
  -p:ContainerRepository=criminalmindsapi
```

Run it locally:

```bash
docker run --rm -p 127.0.0.1:5180:8080 criminalmindsapi:latest
curl http://localhost:5180/health
```

The SQLite database is read-only seed data and is regenerated inside the container on startup. No
volume is required.

## Deployment

`deploy/nginx/criminalmindsapi.stevanfreeborn.com` is a minimal nginx virtual host that proxies to
the container bound on `127.0.0.1:5180`, forwarding the original host, client IP, and scheme so the
rate limiter sees the real client address. Its header comments describe how to install and enable it.
Once DNS points at the VPS, `sudo certbot --nginx -d criminalmindsapi.stevanfreeborn.com` adds TLS and
the HTTP-to-HTTPS redirect.

The deploy workflow publishes the image to Docker Hub and restarts the container over SSH. Configure
these repository secrets:

| Secret               | Purpose                                              |
| -------------------- | ---------------------------------------------------- |
| `DOCKERHUB_USERNAME` | Docker Hub account and image namespace               |
| `DOCKERHUB_TOKEN`    | Docker Hub access token                              |
| `TS_OAUTH_CLIENT_ID` | Tailscale OAuth client ID                            |
| `TS_OAUTH_SECRET`    | Tailscale OAuth client secret                        |
| `TS_TAGS`            | Optional Tailscale tag, defaults to `tag:ci`         |
| `SSH_HOST`           | VPS Tailscale hostname, MagicDNS name, or IP address |
| `SSH_USERNAME`       | SSH user                                             |
| `SSH_PRIVATE_KEY`    | SSH private key                                      |
| `SSH_PORT`           | Optional SSH port, defaults to 22                    |

The deploy workflow joins the tailnet with the Tailscale OAuth client before connecting over SSH.
The OAuth client must be allowed to advertise the configured tag (default `tag:ci`), and the VPS must
be reachable on the tailnet. The container is named `criminalmindsapi.stevanfreeborn.com` and published
on `127.0.0.1:5180`.

## License

MIT
