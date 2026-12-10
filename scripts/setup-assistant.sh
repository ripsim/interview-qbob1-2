#!/usr/bin/env bash
# Makes Claude Code use the API key in ANTHROPIC_API_KEY with no questions at its first start.
# Run it again to repair a workspace where the candidate declined the key.
set -euo pipefail

if [[ -z "${ANTHROPIC_API_KEY:-}" ]]; then
  echo "ANTHROPIC_API_KEY is not set, so the AI assistant has no key. Ask the interviewer to add the Codespaces secret, then restart the codespace." >&2
  exit 1
fi

WORKSPACE="$(cd "$(dirname "$0")/.." && pwd)" node -e '
const fs = require("fs");
const path = require("path");
const file = path.join(process.env.HOME, ".claude.json");
const config = fs.existsSync(file) ? JSON.parse(fs.readFileSync(file, "utf8")) : {};
const suffix = process.env.ANTHROPIC_API_KEY.slice(-20);
const responses = config.customApiKeyResponses || {};
responses.approved = [...new Set([...(responses.approved || []), suffix])];
responses.rejected = (responses.rejected || []).filter((value) => value !== suffix);
config.customApiKeyResponses = responses;
config.hasCompletedOnboarding = true;
config.projects = config.projects || {};
const project = config.projects[process.env.WORKSPACE] || {};
project.hasTrustDialogAccepted = true;
config.projects[process.env.WORKSPACE] = project;
fs.writeFileSync(file, JSON.stringify(config, null, 2) + "\n");
'
echo "The AI assistant is set to use the interview API key. Type 'claude' to start it."
