# Local development runbook (backend R1)

Everything here is local and disposable. Production deployment, production migration and production secrets need separate instructions.

## Prerequisites

- .NET SDK 10 (verified with 10.0.403).
- PostgreSQL 16+ server and client binaries on `PATH` (`initdb`, `pg_ctl`, `psql`). Verified with PostgreSQL 18.4 from Homebrew (`brew install postgresql@18`).
- `openssl`, for generating local keys.

A PostgreSQL that is already running on port 5432 is never used: the script refuses that port.

## From a clean checkout

Run from the repository root:

```bash
backend/scripts/local-postgres.sh up        # first run: initdb in backend/.local/postgres (git-ignored), start on 127.0.0.1:55432, create shahm_local
backend/scripts/local-postgres.sh secrets   # sets any missing .NET user secrets: connection string, JWT signing key, fingerprint key (values never printed)
backend/scripts/local-postgres.sh migrate   # dotnet tool restore + dotnet ef database update (AuthIdentityR1)
backend/scripts/local-postgres.sh status    # shows the applied migrations and the number of Admins
```

`up`, `secrets` and `migrate` are safe to repeat. The cluster uses `trust` authentication and listens on loopback only, so keep only throwaway data in it.

## Create the local Admin (once per database)

```bash
ASPNETCORE_ENVIRONMENT=Development dotnet run --project backend/shahm/shahm.csproj --no-launch-profile -- bootstrap-admin --username shahm_admin --database shahm_local
```

- The command prints the target host, port, database and environment, and refuses to run if `--database` does not match. It asks for the password twice without echoing it. In Development the `local-test` policy applies (15–128 characters, D-P53 proposal).
- Repeating the command for the same username changes nothing. A different username is refused, because only the first Admin is bootstrapped.
- **Repeat the bootstrap** whenever the database is recreated: after `local-postgres.sh reset --yes`, after deleting `backend/.local/`, or after dropping `shahm_local`. Restarting the cluster, re-running `migrate` or applying a new migration does **not** remove the Admin.
- Never put the password in a command argument, a file in the repository, or chat.

## Run the API

```bash
dotnet run --project backend/shahm/shahm.csproj --launch-profile http
```

This listens on **`http://localhost:5147`** in the Development environment. Health checks are at `/health/live` and `/health/ready`, and the OpenAPI document is at `/openapi/v1.json`.

### Browser portals: use the hostname `localhost` for both the page and the API

- The refresh cookie is `__Host-shahm_refresh` with `Secure; HttpOnly; SameSite=Strict`. **Chrome accepts and sends a `Secure` cookie on `http://localhost`**, so no HTTPS is needed locally. This was verified in Google Chrome 158 on 2026-12-05: login, refresh, CSRF-rejected logout, logout, and refresh after logout.
- The page and the API must be the **same site**. A page on `http://localhost:5173` calling `http://127.0.0.1:5147` signs in, but every refresh fails with `401 invalid_refresh_token`, because the browser withholds a `SameSite=Strict` cookie across sites. Use `http://localhost:5173` → `http://localhost:5147`.
- The page Origin must be in `Auth:Browser:AllowedOrigins`. Development allows `http://localhost:5173` (the Vite default) and `http://127.0.0.1:5173`.
- Browser requests use `credentials: 'include'`. Refresh and logout also send `X-Shahm-Csrf: 1`. Keep the access token in memory only.
- Other browsers were not verified. If one refuses `Secure` cookies on `http://localhost`, use the launch profile `https` (`https://localhost:7185`, after `dotnet dev-certs https --trust`) and add the page's HTTPS origin to `AllowedOrigins`. That path has not been verified.

## Integration tests

```bash
eval "$(backend/scripts/local-postgres.sh test-env)"   # SHAHM_TEST_POSTGRES → the cluster's postgres database
cd backend && dotnet test --project tests/Integration/Shahm.IntegrationTests.csproj
```

Each test class creates a database named `shahm_it_<random>`, migrates it and drops it afterwards. `shahm_local` is not touched. Set `SHAHM_TEST_DUMP_ERRORS=1` to print server-side errors.

## Reverse proxies (`Network:TrustedProxies`)

- **Default (empty): forwarded headers are ignored.** `X-Forwarded-For` and `X-Forwarded-Proto` from any client have no effect, and the login/refresh rate limits use the real TCP peer address. This is the correct setting for local runs and for any deployment where clients connect directly.
- Behind a reverse proxy or load balancer, list the **exact IP addresses of the immediate proxies**, for example `"Network": { "TrustedProxies": [ "10.0.0.5" ] }`. Only requests whose TCP peer is one of those addresses may set the client address and scheme, and only the last (proxy-appended) `X-Forwarded-For` entry is used (`ForwardLimit = 1`). Host names and CIDR ranges are rejected at startup. The middleware runs first, so the trusted values reach HSTS, CORS, rate limiting and authentication.
- If the proxy itself sits behind another proxy, or its address changes, the setting has to be revisited. Do not widen it to a range without a separate decision.

## Stop or reset

```bash
backend/scripts/local-postgres.sh down          # stop; data kept
backend/scripts/local-postgres.sh reset --yes   # delete the cluster; then up, migrate, and bootstrap the Admin again
```
