# Lab 07: Git and GitHub: Setup and Clone

> Provisional practice exercise: the assigned tutorial title and content could not be retrieved. Confirm the topic with the teacher before final submission.

## Objective
Create a practice repository on GitHub, configure Git and clone it to a computer.

## Tools
Git, GitHub account and Git Bash or a terminal.

## Procedure
1. In GitHub, create a private repository named `smt-git-practice` and initialize it with a README. Use this separate practice repository for Labs 7-10.
2. Install Git if necessary and open Git Bash.
3. Run the following commands (replace YOUR_EMAIL with your GitHub email or a GitHub no-reply email).

```bash
git --version
git clone https://github.com/RanaBadarMunir313/smt-git-practice.git
cd smt-git-practice
git config user.name "Rana Badar Munir"
git config user.email "YOUR_EMAIL"
git status
git remote -v
```

## Expected observation
A local repository is created, `git status` reports the current branch, and `git remote -v` shows origin. Authenticate using GitHub's approved sign-in mechanism if requested.

## Evidence
After creating the practice repository, capture your own terminal showing the actual clone, status and remote after completing the steps. The local-only demonstration is not a GitHub screenshot.

## Result
Local cloning and remote configuration were exercised using a test repository; cloning the private GitHub repository on your own computer remains a practice task.

## Teacher-supplied tutorial links (not accessible for verification)
- https://youtu.be/QzvYAsYW8NQ
- https://youtu.be/U8MzmoG9y0w
