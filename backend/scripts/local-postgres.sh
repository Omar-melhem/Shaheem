#!/usr/bin/env bash
# Local, disposable PostgreSQL for SHAHM backend development and integration tests.
#
# Creates a private cluster under backend/.local/postgres (git-ignored), listening only on
# 127.0.0.1 on a non-default port (55432), so it never touches a PostgreSQL on 5432.
# Authentication is "trust" for loopback only: this cluster is for local data you can throw away.
#
# Usage (from anywhere):
#   backend/scripts/local-postgres.sh up        # init (first run) + start + create shahm_local
#   backend/scripts/local-postgres.sh migrate   # apply EF Core migrations to shahm_local
#   backend/scripts/local-postgres.sh secrets   # set missing .NET user secrets (values never printed)
#   backend/scripts/local-postgres.sh status
#   backend/scripts/local-postgres.sh test-env  # prints the SHAHM_TEST_POSTGRES export line
#   backend/scripts/local-postgres.sh down      # stop the cluster (data kept)
#   backend/scripts/local-postgres.sh reset --yes  # stop and DELETE the cluster; bootstrap the Admin again afterwards
#
# Environment overrides: SHAHM_PG_PORT (default 55432), SHAHM_PG_DATA (default backend/.local/postgres),
# SHAHM_PG_USER (default shahm_dev), SHAHM_PG_DATABASE (default shahm_local).
set -euo pipefail

BACKEND_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PORT="${SHAHM_PG_PORT:-55432}"
DATA="${SHAHM_PG_DATA:-$BACKEND_DIR/.local/postgres}"
PGUSER_NAME="${SHAHM_PG_USER:-shahm_dev}"
DATABASE="${SHAHM_PG_DATABASE:-shahm_local}"
PROJECT="$BACKEND_DIR/shahm/shahm.csproj"
CONNECTION="Host=127.0.0.1;Port=$PORT;Username=$PGUSER_NAME;Database=$DATABASE"

die() { echo "local-postgres: $*" >&2; exit 1; }
need() { command -v "$1" >/dev/null 2>&1 || die "'$1' not found. Install PostgreSQL 16+ client and server binaries (e.g. 'brew install postgresql@18')."; }
psql_admin() { psql -X -h 127.0.0.1 -p "$PORT" -U "$PGUSER_NAME" -d postgres -v ON_ERROR_STOP=1 "$@"; }
running() { pg_ctl -D "$DATA" status >/dev/null 2>&1; }

[[ "$PORT" == "5432" ]] && die "refusing port 5432: that port is reserved for another PostgreSQL. Pick another SHAHM_PG_PORT."

cmd_up() {
  need initdb; need pg_ctl; need psql
  if [[ ! -s "$DATA/PG_VERSION" ]]; then
    mkdir -p "$DATA"
    echo "Initializing a new cluster in $DATA"
    initdb -D "$DATA" -U "$PGUSER_NAME" --auth=trust --encoding=UTF8 --locale=C >/dev/null
  fi
  if ! running; then
    pg_ctl -D "$DATA" -l "$DATA/server.log" -w \
      -o "-p $PORT -k '$DATA' -c listen_addresses=127.0.0.1" start >/dev/null
  fi
  if [[ -z "$(psql_admin -Atc "SELECT 1 FROM pg_database WHERE datname = '$DATABASE'")" ]]; then
    psql_admin -qc "CREATE DATABASE \"$DATABASE\"" && echo "Created database $DATABASE (empty: run 'migrate', then bootstrap the Admin)."
  fi
  echo "PostgreSQL $(psql_admin -Atc 'SHOW server_version') on 127.0.0.1:$PORT, database $DATABASE"
}

cmd_migrate() {
  running || die "the cluster is not running; run 'up' first."
  (cd "$BACKEND_DIR" && dotnet tool restore >/dev/null && \
    dotnet ef database update --project "$PROJECT" --connection "$CONNECTION")
}

cmd_secrets() {
  need dotnet; need openssl
  local existing
  existing="$(dotnet user-secrets list --project "$PROJECT" 2>/dev/null | sed 's/ = .*//')"
  set_if_missing() {
    if grep -qx "$1" <<<"$existing"; then echo "kept    $1"; else
      dotnet user-secrets set --project "$PROJECT" "$1" "$2" >/dev/null && echo "set     $1"; fi
  }
  set_if_missing "ConnectionStrings:Shahm" "$CONNECTION"
  set_if_missing "Auth:Jwt:SigningKey" "$(openssl rand -base64 32)"
  set_if_missing "Auth:IdempotencyFingerprintKey" "$(openssl rand -base64 32)"
}

cmd_status() {
  if running; then
    echo "running: 127.0.0.1:$PORT, data $DATA"
    psql -X -h 127.0.0.1 -p "$PORT" -U "$PGUSER_NAME" -d "$DATABASE" -Atc \
      "SELECT 'migrations: ' || coalesce(string_agg(migration_id, ', '), 'none') FROM system.__ef_migrations_history" 2>/dev/null \
      || echo "migrations: none (run 'migrate')"
    psql -X -h 127.0.0.1 -p "$PORT" -U "$PGUSER_NAME" -d "$DATABASE" -Atc \
      "SELECT 'admins: ' || count(*) FROM auth.user_roles ur JOIN auth.roles r ON r.id = ur.role_id WHERE r.name = 'Admin'" 2>/dev/null || true
  else
    echo "stopped (data dir: $DATA)"
  fi
}

cmd_down() { running && pg_ctl -D "$DATA" -m fast -w stop >/dev/null; echo "stopped"; }

cmd_reset() {
  [[ "${1:-}" == "--yes" ]] || die "reset deletes $DATA and every local database in it. Re-run with --yes."
  [[ "$DATA" == "$BACKEND_DIR/.local/"* || -n "${SHAHM_PG_DATA:-}" ]] || die "unexpected data dir $DATA"
  running && pg_ctl -D "$DATA" -m fast -w stop >/dev/null
  rm -rf -- "$DATA"
  echo "Deleted $DATA. Next: up, migrate, then bootstrap the Admin again (the old Admin is gone)."
}

cmd_test_env() { echo "export SHAHM_TEST_POSTGRES=\"Host=127.0.0.1;Port=$PORT;Username=$PGUSER_NAME;Database=postgres\""; }

case "${1:-}" in
  up) cmd_up ;;
  migrate) cmd_migrate ;;
  secrets) cmd_secrets ;;
  status) cmd_status ;;
  test-env) cmd_test_env ;;
  down) cmd_down ;;
  reset) shift; cmd_reset "$@" ;;
  *) sed -n '2,20p' "${BASH_SOURCE[0]}"; exit 2 ;;
esac
