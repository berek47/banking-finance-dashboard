#!/usr/bin/env bash
set -euo pipefail

BASE_URL="${BASE_URL:-http://127.0.0.1:5015}"
EMAIL="${EMAIL:-admin@atlasbank.local}"
PASSWORD="${PASSWORD:-Password123!}"
COOKIE_JAR="$(mktemp)"
LOGIN_HTML="$(mktemp)"
TRANSFERS_HTML="$(mktemp)"
REPORTS_HTML="$(mktemp)"
HEADERS_FILE="$(mktemp)"

cleanup() {
  rm -f "$COOKIE_JAR" "$LOGIN_HTML" "$TRANSFERS_HTML" "$REPORTS_HTML" "$HEADERS_FILE"
}
trap cleanup EXIT

log() {
  printf '\n[%s] %s\n' "smoke" "$1"
}

require_contains() {
  local file="$1"
  local expected="$2"

  if ! grep -Fq "$expected" "$file"; then
    echo "Expected to find '$expected' in $file"
    exit 1
  fi
}

extract_antiforgery_token() {
  local file="$1"
  perl -0ne 'print $1 if /name="__RequestVerificationToken" type="hidden" value="([^"]+)"/' "$file"
}

extract_option_value() {
  local file="$1"
  local label="$2"
  perl -0ne '
    my $label = shift @ARGV;
    if (/<option value="([^"]+)">\Q$label\E<\/option>/) {
      print $1;
    }
  ' "$label" "$file"
}

wait_for_ready() {
  log "Waiting for readiness at $BASE_URL/health/ready"

  for _ in $(seq 1 60); do
    if curl -fsS "$BASE_URL/health/ready" >/dev/null 2>&1; then
      return 0
    fi
    sleep 2
  done

  echo "Application did not become ready in time."
  exit 1
}

wait_for_ready

log "Fetching login page"
curl -fsSL -c "$COOKIE_JAR" "$BASE_URL/login" -o "$LOGIN_HTML"
LOGIN_TOKEN="$(extract_antiforgery_token "$LOGIN_HTML")"

if [[ -z "${LOGIN_TOKEN:-}" ]]; then
  echo "Unable to extract login anti-forgery token."
  exit 1
fi

log "Posting login form"
curl -fsSL \
  -b "$COOKIE_JAR" \
  -c "$COOKIE_JAR" \
  -D "$HEADERS_FILE" \
  -X POST "$BASE_URL/login" \
  --data-urlencode "__RequestVerificationToken=$LOGIN_TOKEN" \
  --data-urlencode "Email=$EMAIL" \
  --data-urlencode "Password=$PASSWORD" \
  -o /dev/null

if ! grep -Eq '^location: /(\r)?$|^location: /\?(\r)?$' "$HEADERS_FILE"; then
  echo "Login did not redirect to dashboard."
  cat "$HEADERS_FILE"
  exit 1
fi

log "Validating dashboard"
curl -fsSL -b "$COOKIE_JAR" "$BASE_URL/" -o "$LOGIN_HTML"
require_contains "$LOGIN_HTML" "Welcome back"
require_contains "$LOGIN_HTML" "Accounts"
require_contains "$LOGIN_HTML" "Recent transactions"

log "Fetching transfers page"
curl -fsSL -b "$COOKIE_JAR" "$BASE_URL/transfers" -o "$TRANSFERS_HTML"
TRANSFER_TOKEN="$(extract_antiforgery_token "$TRANSFERS_HTML")"
SOURCE_ID="$(extract_option_value "$TRANSFERS_HTML" "Operations Reserve (4182)")"
DESTINATION_ID="$(extract_option_value "$TRANSFERS_HTML" "Noah Carter · Advisory Income (1028)")"

if [[ -z "${TRANSFER_TOKEN:-}" || -z "${SOURCE_ID:-}" || -z "${DESTINATION_ID:-}" ]]; then
  echo "Unable to extract transfer form inputs."
  exit 1
fi

log "Posting transfer form"
curl -fsSL \
  -b "$COOKIE_JAR" \
  -c "$COOKIE_JAR" \
  -X POST "$BASE_URL/transfers" \
  --data-urlencode "__RequestVerificationToken=$TRANSFER_TOKEN" \
  --data-urlencode "Form.SourceAccountId=$SOURCE_ID" \
  --data-urlencode "Form.DestinationAccountId=$DESTINATION_ID" \
  --data-urlencode "Form.Amount=100" \
  --data-urlencode "Form.Memo=CI smoke transfer" \
  -o "$TRANSFERS_HTML"

require_contains "$TRANSFERS_HTML" "Transfer completed successfully."
require_contains "$TRANSFERS_HTML" "CI smoke transfer"

log "Checking reports page"
curl -fsSL -b "$COOKIE_JAR" "$BASE_URL/reports" -o "$REPORTS_HTML"
require_contains "$REPORTS_HTML" "Cash flow and category analysis"
require_contains "$REPORTS_HTML" "Category breakdown"
require_contains "$REPORTS_HTML" "ETB1,350.00"

log "Checking authenticated runtime endpoint"
curl -fsSL -b "$COOKIE_JAR" "$BASE_URL/api/ops/runtime" >/dev/null

log "Smoke test passed"
