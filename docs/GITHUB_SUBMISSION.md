# Publish the W04 project to a new public GitHub repository

The official BYU-Idaho assignment explicitly asks for a **new public GitHub repository**. A ZIP file on your computer is not the repository submission.

## Part A — Create the repository on GitHub

1. Sign into your own GitHub account at https://github.com/.
2. Select the `+` menu in the top-right and choose **New repository**.
3. Repository name: `eseoghene-connect-four-w04` (or another course-appropriate unique name).
4. Description: `BYU-Idaho CSE 325 W04 Connect Four game built with ASP.NET Core Blazor; includes a Move Ledger feature.`
5. Choose **Public**. The assignment specifically requires a public repository.
6. Do not initialise with a README, .gitignore or licence because this project already includes them. (If GitHub creates a README anyway, the first push may need to be reconciled; the easiest beginner path is to leave all initialisation boxes unchecked.)
7. Select **Create repository**.
8. Leave the GitHub page open. It will show a repository URL and setup instructions.

## Part B — Push the extracted project

Open PowerShell or the VS Code terminal in the extracted `W04_ConnectFour_Assignment` folder. Confirm you are in the folder that contains `README.md`, `ConnectFour`, `tests`, and `docs`.

Run these commands one at a time:

```powershell
git init
git branch -M main
git add .
git status
git commit -m "Complete W04 Blazor Connect Four assignment"
```

If Git asks you to identify yourself, use the name and email associated with your own GitHub account:

```powershell
git config --global user.name "Your GitHub display name"
git config --global user.email "your-github-verified-email@example.com"
```

Then repeat the commit command. Do not put passwords or personal access tokens in these commands or in source files.

Now connect the repository. Replace `YOUR-GITHUB-USERNAME` with your actual GitHub username:

```powershell
git remote add origin https://github.com/YOUR-GITHUB-USERNAME/eseoghene-connect-four-w04.git
git push -u origin main
```

GitHub may open a browser sign-in or authorisation flow. Complete it on GitHub. Do not share credentials or tokens in ChatGPT or commit them into the project.

## Part C — Verify the repository

1. Refresh the new GitHub repository page.
2. Confirm you can see `ConnectFour`, `tests`, `docs`, `scripts`, `.github`, and `README.md`.
3. Open `ConnectFour/Components/Board.razor` in GitHub and check it contains the game component.
4. Open `ConnectFour/Services/GameState.cs` and check it contains the game logic.
5. Open `docs/VIDEO_DEMONSTRATION_SCRIPT.md` only as a preparation guide; do not mistake it for the required video.
6. Open the **Actions** tab. The included workflow should attempt to restore/build both application and logic-check project on the GitHub-hosted runner. Wait for completion and investigate any red failure before claiming CI passed.
7. Copy the public repository URL, for example `https://github.com/YOUR-GITHUB-USERNAME/eseoghene-connect-four-w04`.

## If you change the project after the first push

From the project root:

```powershell
git add .
git commit -m "Improve Connect Four game and move ledger"
git push
```

## Public visibility warning

A public repository can be viewed by anyone. Never commit passwords, API keys, private school records, browser profiles, or other secrets. The `.gitignore` file excludes common build output and local IDE settings, but it cannot identify every secret automatically. Review `git status` before each commit.
