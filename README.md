# W04 Assignment — Eseoghene Connect Four

A complete beginner-oriented ASP.NET Core Blazor Web App implementing the BYU-Idaho CSE 325 Week 04 Connect Four assignment, plus a working **Move Ledger** as the additional feature.

## What's included

- `ConnectFour/` — the runnable .NET 10 Blazor Web App.
- `ConnectFour/Components/Board.razor` — the interactive 7-column × 6-row game component and colour parameters.
- `ConnectFour/Services/GameState.cs` — game rules, turn state, gravity, win detection, tie detection, reset, and win-line highlighting.
- `ConnectFour/Models/MoveRecord.cs` — the move-history record used by the additional feature.
- `tests/ConnectFour.LogicChecks/` — dependency-free console regression checks for game logic.
- `docs/BEGINNER_GUIDE.md` — Windows 11 installation and run instructions.
- `docs/TUTORIAL_MAPPING.md` — mapping to all eight Microsoft Learn module units and BYU-I requirements.
- `docs/VIDEO_DEMONSTRATION_SCRIPT.md` — a natural first-person outline for recording the required demonstration.
- `docs/GITHUB_SUBMISSION.md` — public GitHub repository instructions.
- `docs/FINAL_CHECKLIST.md` — rubric and submission checks.
- `docs/PROJECT_WALKTHROUGH.md` — how the app starts, how moves flow through the code, and how win detection works.
- `docs/VERIFICATION_STATUS.md` — exact checks performed and what still needs a real .NET run.
- `docs/DEADLINE_NOTE.md` — due-date and Canvas field clarification.
- `.github/workflows/build.yml` — GitHub Actions build workflow.
- `scripts/verify_source.py` — structural checks for important source requirements.

## Requirements

- Windows 10/11 (Windows 11 recommended), macOS, or Linux.
- .NET 10 SDK.
- A modern browser (Edge or Chrome recommended).
- Git for publishing the repository.

This project targets .NET 10 LTS. The Microsoft Learn tutorial originally instructs learners to use .NET 8, but .NET 8 reached end of support on November 10, 2026. .NET 10 is the supported LTS choice at the time this W04 package was prepared. See the official .NET policy: https://dotnet.microsoft.com/en-us/platform/support/policy

## Fast start (Windows PowerShell)

Open PowerShell in the extracted `W04_ConnectFour_Assignment` folder:

```powershell
dotnet --info
dotnet restore .\ConnectFour\ConnectFour.csproj
dotnet build .\ConnectFour\ConnectFour.csproj
dotnet run --project .\ConnectFour\ConnectFour.csproj
```

Open the HTTPS or HTTP localhost URL printed in the terminal (usually `https://localhost:7264` or `http://localhost:5264`). Use the exact URL printed by your own run.

Run the included logic regression checks in a second terminal:

```powershell
dotnet run --project .\tests\ConnectFour.LogicChecks\ConnectFour.LogicChecks.csproj
```

Run the source/package checks:

```powershell
python .\scripts\verify_source.py
```

## Play

1. Player 1 starts.
2. Select one of the seven arrow/number buttons to drop a counter into that column.
3. A counter falls to the lowest empty cell.
4. Players alternate turns.
5. Four connected counters horizontally, vertically, or diagonally wins.
6. A full board without a winner is a draw.
7. Select **New game** to reset the board and move ledger.

## Additional feature

The Move Ledger records every successful move in the current game, in order. Each entry shows move number, player, selected column, and landing row. Failed moves are not recorded. It clears on New game. This feature directly matches one of the official BYU-I assignment's suggested additional features.

## Important submission distinction

The official BYU-I assignment asks you to push the project to a **new public GitHub repository**, record a video in your own voice demonstrating and explaining the additional feature, upload the video to YouTube (Unlisted is acceptable), and submit the **repository URL and video URL** in Canvas. It does not require a hosted production website in the published instructions. If your Canvas page shows different fields, follow the instructor's directions as well. The code ZIP itself is not a GitHub URL or a video URL.

## Verification status

The package has been checked for required file presence, source structure, and ZIP integrity. A .NET SDK is not installed in the authoring environment, so no claim is made that `dotnet build`, a live browser session, or the video upload has already succeeded. Perform the local build and logic checks above before submitting. The console regression project covers key rules and should print all checks as PASS if the code builds and the logic behaves as intended.
