# Official tutorial and assignment mapping

This document maps the deliverable to the official BYU-Idaho instructions and Microsoft's eight-unit learning module. Read it as a companion checklist while completing the actual Microsoft Learn module.

## Official BYU-Idaho W04 requirements

The assignment page says to complete all units in Microsoft's **Build a Connect Four game with Blazor** module, create one additional feature, push the app to a new public GitHub repository, record a video of the running application in the student's own voice explaining the additional feature, upload that video to YouTube (Unlisted is acceptable), and submit the repository and video URLs in Canvas.

Official assignment: https://byui-cse.github.io/cse325-ww-course/week04/assignment-04.html

Microsoft Learn module: https://learn.microsoft.com/en-us/training/modules/dotnet-connect-four/

## Microsoft module — all eight units

| Unit | Topic | Where it appears in this project / what you do |
|---|---|---|
| 1 | Introduction | Read the Microsoft module introduction and objectives. This app is a browser-based two-player Connect Four game. |
| 2 | Blazor | `ConnectFour/` is an ASP.NET Core Blazor Web App. It uses Razor components, C# event handlers, and Interactive Server rendering. |
| 3 | Exercise — Blazor | `Components/Pages/Home.razor` hosts the game. `Components/Board.razor` is a reusable board component. It displays a 6 × 7 grid and the page has custom CSS. |
| 4 | Game logic | `Services/GameState.cs` holds game state and rules separately from UI markup. It represents the 42 cells, player turns, win/tie status and reset. |
| 5 | Exercise — Game logic | `Program.cs` registers `GameState` for dependency injection. `Board.razor` injects it, uses `OnInitialized`, handles column click events, places pieces with gravity, catches invalid/full/finished moves, announces a winner/draw, highlights a winning line and resets the game. |
| 6 | Exercise — Customization using parameters | `Board.razor` exposes typed `Color` parameters for board, Player 1 and Player 2. `Home.razor` passes a custom pine / terracotta / aged-gold palette. The CSS variables are set from these parameters. |
| 7 | Module assessment | Open Microsoft Learn and complete its assessment yourself while signed in. The project cannot record a pass in your Learn profile. |
| 8 | Summary | Review the module's learning outcomes and compare them with this table and your actual running application. |

## Original Microsoft example compared with this project

The Microsoft exercise uses a 42-position array, a `GameState` class, dependency injection, click events, error handling, a reset control and component colour parameters. This project preserves those learning concepts while using a clearer six-by-seven grid model and current Blazor Web App hosting. The UI and logic remain separated.

The service is registered as **Scoped**, not Singleton. With Interactive Server, a scoped service is associated with a user's Blazor circuit. A singleton could expose one shared mutable game board to multiple visitors. Per-circuit scope is the safer fit for independent player sessions.

The Microsoft example uses .NET 8 in its original exercise instructions. .NET 8 reached end of support on November 10, 2026. This assignment build targets .NET 10 LTS, which remains supported through November 14, 2028. Check Microsoft's current support policy if the course requires a specific framework version.

## Rubric mapping

### Criterion 1 — Develop .NET Application (10 points)

Demonstrate the working application in your video. Show the board, seven column controls, two players alternating, counters falling to the lowest open position, a horizontal/vertical/diagonal win, winner announcement, game-over lockout, and New game reset. A repository is required even though the full 10-point rating expects a video demonstration.

### Criterion 2 — Additional Feature / Function (3 points)

The **Move Ledger** is an additional feature. Show that it adds a record after each move with the player, column, row and move number. Explain that unsuccessful drops are not logged and that New game clears the ledger. Do this in your own voice in the video.

## Submission items

- Public GitHub repository URL containing the full source.
- YouTube video URL (Unlisted or Public) showing the running app and explaining the Move Ledger in your own voice.
- Canvas submission fields exactly as provided by your course. The official published assignment explicitly asks for repository and video URLs.
