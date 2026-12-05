# SHAHM API image (Staging). Build context: backend/ — e.g. from the repository root:
#   docker build --file backend/Dockerfile --tag shahm-api-staging:local backend
# No secret is passed at build time or stored in a layer: configuration (connection string, keys,
# team access digests, approvals) comes from the runtime environment. Without ASPNETCORE_ENVIRONMENT and
# a valid auth configuration the process refuses to start. Migrations and the first Admin are never
# applied by this image; they are separate operator steps.
#
# Base images pinned by tag and multi-arch digest (verified 2026-12-05: SDK 10.0.404, ASP.NET Core
# runtime 10.0.15; the app's ASP.NET packages are 10.0.14 and roll forward to the 10.0.15 runtime).
# Bump both deliberately for security patches.

FROM mcr.microsoft.com/dotnet/sdk:10.0.404@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff AS build
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
WORKDIR /src
COPY shahm/shahm.csproj shahm/
RUN dotnet restore shahm/shahm.csproj
COPY shahm/ shahm/
RUN dotnet publish shahm/shahm.csproj -c Release --no-restore -p:UseAppHost=false -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0.15@sha256:446dbac5f41166b69462c29c109999b5bfc893993c4fe112cfe4a25e953272c5 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=10000 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1
EXPOSE 10000
COPY --from=build /app/publish/ .
USER app
ENTRYPOINT ["dotnet", "shahm.dll"]
