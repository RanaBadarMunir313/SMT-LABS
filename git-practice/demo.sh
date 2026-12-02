#!/usr/bin/env bash
# Local-only demonstration: creates isolated temporary repositories and deletes them on exit.
set -euo pipefail
export GIT_TERMINAL_PROMPT=0
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
cd "$work"
run() { printf '\n$'; printf ' %q' "$@"; printf '\n'; "$@"; }
section() { printf '\n========== %s ==========\n' "$1"; }
section 'Lab 7: local setup and clone'
run git --version
run git init --bare --initial-branch=main remote.git
run git clone remote.git smt-git-practice
cd smt-git-practice
run git config user.name 'SMT Local Demo'
run git config user.email 'demo@example.invalid'
printf '# SMT Git Practice\n' > README.md
run git add README.md
run git commit -m 'Initial README'
run git push -u origin main
run git status -sb
run git remote -v
section 'Lab 8: stage, commit and push'
printf 'DigestBot converts text into a summary.\n' > project.txt
run git status --short
run git add project.txt
run git status --short
run git commit -m 'Add project description'
run git push origin main
run git log --oneline -3
section 'Lab 9: branch and merge'
run git switch main
run git pull --ff-only origin main
run git switch -c feature-summary
printf 'Summary feature notes.\n' > summary.txt
run git add summary.txt
run git commit -m 'Add summary notes'
run git push -u origin feature-summary
run git switch main
run git merge --no-ff feature-summary -m 'Merge summary feature'
run git push origin main
run git log --oneline --graph --all -6
section 'Lab 10 part 1: local equivalent of branch integration (not a GitHub PR)'
run git switch -c feature-readme
printf 'Usage: paste text, then request a summary.\n' > usage.txt
run git add usage.txt
run git commit -m 'Add usage instructions'
run git push -u origin feature-readme
run git switch main
run git merge --no-ff feature-readme -m 'Integrate usage instructions locally'
run git push origin main
section 'Lab 10 part 2: create and resolve a local conflict'
run git switch -c conflict-demo
printf 'DigestBot creates short summaries.\n' > project.txt
run git add project.txt
run git commit -m 'Update description on feature branch'
run git switch main
printf 'DigestBot summarizes text on the web.\n' > project.txt
run git add project.txt
run git commit -m 'Update description on main'
if run git merge conflict-demo; then
  printf 'Unexpected: conflict did not occur.\n' >&2; exit 1
else
  run git status --short
  run cat project.txt
fi
printf 'DigestBot summarizes text on the web into short summaries.\n' > project.txt
run git add project.txt
run git commit -m 'Resolve project description conflict'
run git push origin main
run git status -sb
run git log --oneline --graph --all -10
run git show origin/main:project.txt
run git show origin/main:summary.txt
run git show origin/main:usage.txt
printf '\nPASS: local clone, commit, push, branches, merges and conflict resolution.\n'
