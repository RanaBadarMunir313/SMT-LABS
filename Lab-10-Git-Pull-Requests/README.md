# Lab 10: Git and GitHub: Pull Request and Conflict Resolution

> Provisional practice exercise: the assigned tutorial title and content could not be retrieved. Confirm the topic with the teacher before final submission.

## Objective
Practice a pull request workflow and understand how merge conflicts are resolved.

## Part 1 - Pull request
In a separate practice repository, create a new branch and push a proposed change:

```bash
git switch main
git pull --ff-only origin main
git switch -c feature-readme
printf 'Usage: paste text, then request a summary.\n' > usage.txt
git add usage.txt
git commit -m "Add usage instructions"
git push -u origin feature-readme
```

On GitHub: open the repository, choose Compare & pull request (or Pull requests > New pull request), select base main and compare feature-readme, create the PR, review its changes and merge it if appropriate. Then update the local main branch:

```bash
git switch main
git pull --ff-only origin main
```

## Part 2 - Merge conflicts
A conflict can occur when two branches change the same line differently. In the separate practice repository, after completing Labs 8-9 and Part 1, run:

```bash
git switch main
git pull --ff-only origin main
git switch -c conflict-demo
printf 'DigestBot creates short summaries.\n' > project.txt
git add project.txt
git commit -m "Update description on feature branch"
git switch main
printf 'DigestBot summarizes text on the web.\n' > project.txt
git add project.txt
git commit -m "Update description on main"
git merge conflict-demo
git status
```

The last merge should report a conflict. Open project.txt and remove the conflict markers, leaving one combined line: "DigestBot summarizes text on the web into short summaries." Save the file, then run:

```bash
git add project.txt
git commit -m "Resolve project description conflict"
git push origin main
```

Only use these resolution commands if a merge is in progress and project.txt is the conflicted file. A reproducible local conflict demonstration is in [demo.sh](../git-practice/demo.sh).

## Evidence
Capture the PR page with its merged status and, if you perform the conflict exercise, the conflict and resolution terminal outputs.

## Result
A conflicting local merge and its resolution were tested. The GitHub pull-request exercise and the teacher tutorial still require verification.

## Teacher-supplied tutorial links (not accessible for verification)
- https://www.youtube.com/watch?v=_Or6UoNxG_Q
- https://www.youtube.com/watch?v=E-1ddOLyz0Y
