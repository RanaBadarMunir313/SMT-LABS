# Lab 08: Git and GitHub: Add, Commit and Push

## Objective
Track a new file, record a commit, and push the commit to a remote repository.

## Procedure
Use a separate cloned practice repository from Lab 7 (Git Bash commands).

```bash
cd smt-git-practice
printf 'DigestBot converts text into a summary.\n' > project.txt
git status
git add project.txt
git commit -m "Add project description"
git push origin main
git log --oneline -3
```

If already inside the practice repository, skip the cd command. If its default branch is not main, replace main with its actual name. Refresh GitHub to view the file and commit.

## Explanation
- git add stages the file for the next commit.
- git commit records a snapshot in the local repository.
- git push sends local commits to the remote.

## Expected observation
The new project.txt appears in the repository after a successful push. git status should show a clean working tree.

## Evidence
See the repository's actual commit history for the lab upload. Capture your own terminal after practicing the Git commands.

## Result
Staging, committing and pushing were tested against a local bare remote; uploading through the GitHub connector is a separate remote operation.

## Viva (easy Roman Urdu)
Add ka matlab file staging mein rakhna. Commit changes save karta hai local Git mein. Push un commits ko online GitHub par bhejta hai.

## Teacher-supplied tutorial links (not accessible for verification)
- https://youtu.be/Mzmxhs-Ud7Q
