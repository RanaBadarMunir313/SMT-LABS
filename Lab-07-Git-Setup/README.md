# Lab 07: Git and GitHub: Setup and Clone

## Objective
Create a practice repository on GitHub, configure Git and clone it to a computer.

## Tools
Git, GitHub account and Git Bash or a terminal.

## Procedure
1. In GitHub, create a private repository named `smt-git-practice` and initialize it with a README, or use the supplied SMT-LABS repository for reading.
2. Install Git if necessary and open Git Bash.
3. Run the following commands (replace YOUR_EMAIL with your GitHub email or a GitHub no-reply email).

```bash
git --version
git config --global user.name "Rana Badar Munir"
git config --global user.email "YOUR_EMAIL"
git clone https://github.com/RanaBadarMunir313/SMT-LABS.git
cd SMT-LABS
git status
git remote -v
```

## Expected observation
A local repository is created, `git status` reports the current branch, and `git remote -v` shows origin. Authenticate using GitHub's approved sign-in mechanism if requested.

## Evidence
The repository exists on GitHub. Capture your own terminal showing the actual clone, status and remote after completing the steps. The local-only demonstration is not a GitHub screenshot.

## Result
Local cloning and remote configuration were exercised using a test repository; cloning the private GitHub repository on your own computer remains a practice task.

## Viva (easy Roman Urdu)
Git changes record karta hai. GitHub online repository host karta hai. Clone online repo ki local copy banata hai. Origin remote ka naam hai.

## Teacher-supplied tutorial links (not accessible for verification)
- https://youtu.be/QzvYAsYW8NQ
- https://youtu.be/U8MzmoG9y0w
