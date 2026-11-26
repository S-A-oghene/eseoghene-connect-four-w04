# Beginner guide — W04 Connect Four with Blazor

This guide assumes Windows 11 and that you are new to programming. Follow it in order. You do not need to memorise the code before running it.

## 0. Understand what you are building

You are building a web application in C# with Blazor. Blazor lets C# components display a web page and respond to actions such as button clicks. The application has:

- a **Blazor page** (`Home.razor`) that introduces the game;
- a reusable **Board component** (`Board.razor`) that displays the counters and handles button clicks;
- a **GameState service** (`GameState.cs`) that stores the board and applies the rules separately from the visual page;
- a **MoveRecord model** that describes one successful move;
- CSS that controls the board, page layout, colours, counters and responsive display.

A game has seven columns and six rows. Player 1 starts. A counter falls to the lowest available cell in the chosen column. Players alternate. Four connected counters horizontally, vertically, or diagonally wins. If all 42 cells fill without a winner, the game is a draw.

## 1. Install the tools

### 1.1 Install the .NET 10 SDK

1. Open Microsoft's official .NET download page: https://dotnet.microsoft.com/en-us/download/dotnet/10.0
2. Download the **SDK** for Windows x64 (not only the Runtime). Most Windows 11 Intel/AMD laptops use x64.
3. Run the installer. Accept the normal installation options.
4. Close and reopen PowerShell so Windows refreshes its PATH.
5. Verify the installation:

```powershell
dotnet --info
dotnet --list-sdks
```

You should see a `10.0.xxx` SDK. If PowerShell says `dotnet` is not recognised, restart the computer once and try again. If it still fails, reinstall the SDK and check that the installer completed successfully.

**Why .NET 10?** The Microsoft tutorial's original exercise was written for .NET 8. .NET 8 reached end of support on November 10, 2026. This assignment package targets .NET 10 LTS, which is supported until November 14, 2028 according to Microsoft's current support policy. The Blazor concepts and assignment requirements are the same; the project uses the current Blazor Web App hosting model.

### 1.2 Install Visual Studio Code (or Visual Studio 2026)

1. Download Visual Studio Code: https://code.visualstudio.com/
2. Install and open it.
3. Open Extensions (the four-square icon on the left, or press `Ctrl+Shift+X`).
4. Search for and install **C# Dev Kit** by Microsoft. Install its C# dependency if prompted.
5. Optional: install **GitHub Pull Requests** only if you want GitHub integration inside VS Code. It is not required.

Visual Studio 2026 is also suitable. Use the ASP.NET and web development workload and the .NET 10 SDK.

### 1.3 Install Git

1. Download Git for Windows: https://git-scm.com/download/win
2. Install using the normal defaults.
3. Open a new PowerShell window and check:

```powershell
git --version
```

## 2. Extract the assignment ZIP

1. Download `W04_ConnectFour_Assignment.zip` from the ChatGPT conversation.
2. Open File Explorer and find the downloaded ZIP (usually Downloads).
3. Right-click it and select **Extract All...**.
4. Extract it somewhere simple, for example:

`C:\Users\YOUR-WINDOWS-USER\Documents\W04_ConnectFour_Assignment`

Do not work inside the compressed ZIP preview. You must extract it first.

The extracted folder should look like this:

```text
W04_ConnectFour_Assignment
│   README.md
│
├── ConnectFour
│   ├── ConnectFour.csproj
│   ├── Program.cs
│   ├── Components
│   ├── Models
│   ├── Services
│   └── wwwroot
│
├── tests
│   └── ConnectFour.LogicChecks
│
├── docs
└── scripts
```

## 3. Open the project

1. Open Visual Studio Code.
2. Select **File → Open Folder...**.
3. Select the extracted `W04_ConnectFour_Assignment` folder (the parent folder that contains `ConnectFour`, `tests`, `docs`, and `README.md`).
4. If VS Code asks whether you trust the authors, select **Yes, I trust the authors** only because this is the project you intentionally downloaded and are inspecting.
5. Open **Terminal → New Terminal**.

The terminal should start in the assignment root. Check the current folder:

```powershell
Get-Location
Get-ChildItem
```

You should see the `ConnectFour` and `tests` folders.

## 4. Restore, build, and run the web app

Copy and run these commands one at a time in the VS Code terminal:

```powershell
dotnet restore .\ConnectFour\ConnectFour.csproj
```

`restore` downloads/resolves the framework dependencies. This project intentionally has no third-party NuGet package dependencies.

```powershell
dotnet build .\ConnectFour\ConnectFour.csproj
```

`build` compiles the application. The successful result should end with `Build succeeded.` and `0 Error(s)`. Warnings may appear; do not ignore errors.

```powershell
dotnet run --project .\ConnectFour\ConnectFour.csproj
```

Keep this terminal open while using the website. Wait until the terminal prints a local URL, such as:

- `https://localhost:7264`
- `http://localhost:5264`

Open the URL actually printed by your terminal in Edge or Chrome. Do not type a different port based on this example.

### If the browser warns about a development certificate

The first local HTTPS run may ask Windows to trust the ASP.NET Core development certificate. In PowerShell, you can run:

```powershell
dotnet dev-certs https --trust
```

Accept the Windows confirmation, stop the running app with `Ctrl+C`, run `dotnet run` again, and reopen the HTTPS URL. Alternatively use the HTTP localhost URL printed by your own terminal for local demonstration.

### If the port is already in use

Stop any older running instance with `Ctrl+C`. If a different program uses the port, the launch profile may choose a different free port or report the conflict. Use the URL the application successfully prints. Do not edit port settings unless necessary.

## 5. Play and demonstrate the standard game

1. The page should show the heading **Connect Four**.
2. The board should contain 42 empty round spaces: six rows and seven columns.
3. Player 1 should be marked as having the first turn.
4. Click the arrow button labelled `1` to drop a counter in column 1.
5. Click column 7 for Player 2.
6. Continue taking turns. The counters must stack from the bottom upward in each selected column.
7. Make four in a row horizontally, vertically, or diagonally to test a win.
8. After a win, the game must announce the winner, disable further drops and highlight the winning counters.
9. Click **New game**. The board and move ledger should clear and Player 1 should start again.

### Repeatable horizontal-win demonstration

Start a new game. Click these columns in this exact order:

`1, 7, 2, 7, 3, 6, 4`

Player 1 will have four counters along the bottom row (columns 1–4), so Player 1 should win. Player 2's counters are placed away from that line. The Move Ledger should record all seven moves.

## 6. Demonstrate the extra feature — Move Ledger

The rubric awards three additional points for one working custom feature. This project uses the official assignment's suggested **list of moves made during the current game**.

After each successful move, look at the right-hand panel:

- the move number increments;
- the player is recorded as P1 or P2;
- the chosen column is recorded;
- the landing row is recorded (row 1 is the bottom row; row 6 is the top row);
- moves appear in the order they happened;
- rejected moves are not added;
- **New game** clears the history.

Make at least three moves and show that the history updates. Explain this feature in your own voice in the video. Do not just say that it exists; show it working.

## 7. Run the included game-logic checks

Leave the web application running or stop it with `Ctrl+C`; the checks run separately and do not require the browser.

From the assignment root, run:

```powershell
dotnet run --project .\tests\ConnectFour.LogicChecks\ConnectFour.LogicChecks.csproj
```

The test console should list each scenario with `[PASS]` and finish with a summary showing zero failed checks. It checks the initial state, gravity and turn order, horizontal and vertical wins, both diagonal directions, full-column rejection, no moves after a win, and reset behavior.

If the test project reports a failure, do not submit it as fully verified. Save the full terminal error output and seek help fixing it.

## 8. Optional source-package check

If Python 3 is already installed, run:

```powershell
python .\scripts\verify_source.py
```

This checks that important project files and required features are present. It is a static package check, not a substitute for `dotnet build`, the logic checks, or a browser test.

## 9. What you must personally complete in Microsoft Learn

Open the official module: https://learn.microsoft.com/en-us/training/modules/dotnet-connect-four/

Sign in to Microsoft Learn if you want your progress recorded. Work through all eight units, including the assessment, and follow the examples. This package supplies a complete project that maps to those lessons, but it cannot mark the Microsoft Learn units or assessment complete in your account. Review `TUTORIAL_MAPPING.md` alongside the modules.

## 10. Before recording

- Close unrelated tabs and applications.
- Make the browser window large enough to show the whole game and Move Ledger.
- Start the application and confirm it is running without terminal errors.
- Click **New game** so the board is clean at the start of the recording.
- Check your microphone and speak clearly.
- Use your own voice. Explain what you built and demonstrate the Move Ledger rather than narrating a generic description.
- Follow `VIDEO_DEMONSTRATION_SCRIPT.md`.

## 11. What remains for submission

1. Push the source to a **new public GitHub repository**. Follow `GITHUB_SUBMISSION.md`.
2. Record your demonstration in your own voice and upload it to YouTube as **Unlisted** or Public. Follow `VIDEO_DEMONSTRATION_SCRIPT.md`.
3. Open the video on YouTube in a private/incognito browser window (or sign out) to verify the link plays.
4. Submit the public repository URL and video URL in Canvas, following the instructor's exact Canvas fields.

You cannot submit the ZIP download link as the GitHub repository URL or as the video URL. Those URLs exist only after you complete the publishing and recording steps.
