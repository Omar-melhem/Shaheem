#!/usr/bin/env bash
# Issue one Staging team access token for a named developer.
#
#   backend/scripts/team-access-token.sh <member-name> <output-file>
#
# Writes the token ONLY to <output-file> (a new file, mode 600) for private delivery to that developer,
# and prints the Render settings that hold its SHA-256 digest (the server never stores the token).
# Rotation: issue a new token as an additional TeamAccess__Members__<n> entry, deliver it, then delete the
# old entry from Render and redeploy. Never paste a token into chat, tickets, screenshots or the repository.
set -euo pipefail
umask 077
name="${1:-}"; out="${2:-}"
[[ "$name" =~ ^[a-z0-9_-]{2,32}$ ]] || { echo "usage: $0 <member-name a-z0-9_-> <output-file>" >&2; exit 2; }
[[ -n "$out" ]] || { echo "usage: $0 <member-name> <output-file>" >&2; exit 2; }
[[ -e "$out" ]] && { echo "refusing to overwrite $out" >&2; exit 2; }
token="$(openssl rand -base64 32 | tr '+/' '-_' | tr -d '=\n')"
printf '%s\n' "$token" > "$out"
digest="$(printf '%s' "$token" | openssl dgst -sha256 -r | cut -d' ' -f1)"
unset token
echo "Token for '$name' written to $out (mode 600). Deliver it privately, then delete the file."
echo "Render environment entries (next free index <n>):"
echo "  TeamAccess__Members__<n>__Name=$name"
echo "  TeamAccess__Members__<n>__TokenSha256=$digest"
