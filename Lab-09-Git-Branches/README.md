# Lab 09: Git and GitHub: Branching and Merging

> Provisional practice exercise: the assigned tutorial title and content could not be retrieved. Confirm the topic with the teacher before final submission.

## Objective
Create a feature branch, commit a change, merge it into main and push the result.

## Procedure
Run these commands in a separate practice repository (main is the default branch).

```bash
git switch main
git pull --ff-only origin main
git switch -c feature-summary
printf 'Summary feature notes.\n' > summary.txt
git add summary.txt
git commit -m "Add summary notes"
git push -u origin feature-summary
git switch main
git merge --no-ff feature-summary -m "Merge summary feature"
git push origin main
git log --oneline --graph --all -6
```

## Explanation
A branch lets us work on changes separately. A merge combines work from another branch into the current branch. The -u option sets the upstream branch so later pushes can be shorter.

## Expected observation
The feature branch exists and summary.txt appears on main after merging. The graph shows both branch and merge history.

## Evidence
Capture your actual GitHub branch list and main branch file or commit graph after completing the exercise.

## Result
Branch creation and a non-fast-forward merge were tested locally. The exact teacher tutorial is not verified.

## Teacher-supplied tutorial links (not accessible for verification)
- https://www.youtube.com/watch?v=R0g0CKz-uiU
