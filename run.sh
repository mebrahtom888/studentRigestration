#!/usr/bin/env bash
# =====================================================================
#  Student Registration System - one-command launcher (Linux / macOS)
#  Starts MongoDB (if not running) and the ASP.NET Core application.
#  Usage:  ./run.sh          then open  http://localhost:5280
# =====================================================================
set -e

# ---------- configuration ---------------------------------------------
ROOT_DIR="$(cd "$(dirname "$0")" && pwd)"
MONGO_PORT=27017
MONGO_DBPATH="$ROOT_DIR/backend/data/db"
MONGO_LOG="$ROOT_DIR/backend/data/mongod-run.log"
APP_PORT=5280
APP_URL="http://localhost:$APP_PORT"
# ----------------------------------------------------------------------

info()  { printf '\033[1;34m[info]\033[0m  %s\n' "$*"; }
ok()    { printf '\033[1;32m[ok]\033[0m    %s\n' "$*"; }
warn()  { printf '\033[1;33m[warn]\033[0m  %s\n' "$*"; }
fail()  { printf '\033[1;31m[error]\033[0m %s\n' "$*"; exit 1; }

port_open() {
    # $1 = port number
    (exec 3<>"/dev/tcp/127.0.0.1/$1") 2>/dev/null && exec 3>&- 3<&- && return 0
    return 1
}

# ---------- 1. check prerequisites ------------------------------------
command -v dotnet >/dev/null 2>&1 || fail "dotnet SDK not found. Install .NET 10 SDK first."

# ---------- 2. start MongoDB if needed --------------------------------
if port_open "$MONGO_PORT"; then
    ok "MongoDB already running on port $MONGO_PORT"
else
    command -v mongod >/dev/null 2>&1 || fail "mongod not found. Install MongoDB first."
    info "Starting MongoDB (data: $MONGO_DBPATH)..."
    mkdir -p "$MONGO_DBPATH"
    mongod --dbpath "$MONGO_DBPATH" --port "$MONGO_PORT" --fork --logpath "$MONGO_LOG" \
        || fail "Could not start MongoDB. Check log: $MONGO_LOG"
    ok "MongoDB started on port $MONGO_PORT"
fi

# ---------- 3. start the web application ------------------------------
if port_open "$APP_PORT"; then
    ok "Application already running -> $APP_URL"
    exit 0
fi

info "Building and starting the Student Registration System..."
info "Press Ctrl+C to stop."
echo "----------------------------------------------------------------"

cd "$ROOT_DIR/backend"
exec dotnet run --urls "http://localhost:$APP_PORT"
