#!/usr/bin/env bash
# Checks the two written answers: the four sections of answers/01.md, and the review comments
# of answers/02.md. Question 03 is code only and has no answer file.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
sections=("Summary" "Details" "Tests" "Risks")
failures=0

fail() {
  echo "FAIL $1" >&2
  failures=$((failures + 1))
}

answer="$root/answers/01.md"
if [[ ! -f "$answer" ]]; then
  fail "answers/01.md: the file does not exist. Restore it from the repository."
else
  found="$(grep -E '^## ' "$answer" | sed 's/^## *//' | tr '\n' '|')"
  expected="$(printf '%s|' "${sections[@]}")"
  if [[ "$found" != "$expected" ]]; then
    fail "answers/01.md: the headings are '${found%|}'. They must be '${expected%|}', in that sequence."
  else
    for section in "${sections[@]}"; do
      body="$(awk -v s="## $section" '$0 == s {on = 1; next} /^## / {on = 0} on' "$answer" | grep -v '^[[:space:]]*$' || true)"
      if [[ -z "$body" ]]; then
        fail "answers/01.md: the section '$section' is empty. Write at least one sentence."
      elif grep -q 'TODO' <<< "$body"; then
        fail "answers/01.md: the section '$section' still has the TODO placeholder. Replace it with your text."
      fi
    done
  fi
fi

answer="$root/answers/02.md"
if [[ ! -f "$answer" ]]; then
  fail "answers/02.md: the file does not exist. Restore it from the repository."
else
  severities="$(grep -F '**Severity:**' "$answer" || true)"
  if [[ -z "$severities" ]]; then
    fail "answers/02.md: the pull request has no review comments. Select Open pull request and add a comment on a line."
  else
    while IFS= read -r line; do
      value="$(sed -E 's/.*\*\*Severity:\*\*[[:space:]]*//; s/[[:space:]]*$//' <<< "$line")"
      if [[ ! "$value" =~ ^(Critical|Must\ fix|Bug)$ ]]; then
        fail "answers/02.md: the severity '$value' is not valid. Add the comment again in the pull request view."
      fi
    done <<< "$severities"
  fi
fi

if (( failures > 0 )); then
  echo "$failures problem(s) found." >&2
  exit 1
fi

echo "The answers have the required format."
