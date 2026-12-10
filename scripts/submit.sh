#!/usr/bin/env bash
# Checks the answer format, adds the assistant transcripts and the estimated assistant spend,
# then commits the work, pushes it and opens a pull request.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
cd "$root"

scripts/check-answers.sh

transcripts="$HOME/.claude/projects"
if [[ -d "$transcripts" ]]; then
  rm -rf "$root/answers/assistant-transcripts"
  mkdir -p "$root/answers/assistant-transcripts"
  find "$transcripts" -name '*.jsonl' -exec cp {} "$root/answers/assistant-transcripts/" \;
fi

node scripts/assistant-spend.js "$transcripts" > "$root/answers/assistant-spend.md"
spend="$(grep -F '**Total estimate:' "$root/answers/assistant-spend.md")"
echo "AI assistant: ${spend//\*/}"

branch="submission"
git switch -C "$branch"
git add -A
if git diff --cached --quiet; then
  echo "There are no changes to commit."
else
  git commit -m "Interview submission"
fi
git push --force-with-lease -u origin "$branch"

body="Question 1 is in answers/01.md. The review comments of question 2 are in answers/02.md. Question 3 is the code change.

AI assistant spend, from the transcripts. $spend See answers/assistant-spend.md."

if gh pr view "$branch" > /dev/null 2>&1; then
  gh pr edit "$branch" --body "$body"
  echo "The pull request already exists. The push updated it."
else
  gh pr create --base main --head "$branch" --title "Interview submission" --body "$body"
fi
