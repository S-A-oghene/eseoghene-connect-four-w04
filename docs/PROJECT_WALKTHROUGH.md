# Project walkthrough — understand the code you are running

This guide helps you explain the project honestly in your video or to your instructor. It is not necessary to memorise every line, but you should understand the main responsibilities.

## 1. The folder structure

```text
W04_ConnectFour_Assignment/
│
├── ConnectFour/
│   ├── ConnectFour.csproj            .NET web application settings
│   ├── Program.cs                    Starts ASP.NET Core and registers services
│   ├── _Imports.razor                Shared Razor namespaces
│   ├── appsettings.json              Basic application configuration
│   ├── Properties/launchSettings.json Local run addresses
│   ├── Components/
│   │   ├── App.razor                 HTML document and Blazor script
│   │   ├── Routes.razor              URL-to-page routing
│   │   ├── Board.razor               Main interactive Connect Four component
│   │   ├── Layout/MainLayout.razor   Shared header/footer layout
│   │   └── Pages/
│   │       ├── Home.razor            Home page; sets the board colour parameters
│   │       └── Error.razor           Friendly error route
│   ├── Models/MoveRecord.cs          Data shape for one successful move
│   ├── Services/GameState.cs         Board state and all game rules
│   └── wwwroot/app.css               Visual design and responsive styling
│
├── tests/ConnectFour.LogicChecks/    Console-based game logic regression checks
├── docs/                             Beginner, tutorial, video and submission guides
├── scripts/verify_source.py           Static file/source check
└── .github/workflows/build.yml        Build and logic-check automation on GitHub
```

## 2. What happens when the app starts?

1. ASP.NET Core runs `Program.cs`.
2. `AddRazorComponents().AddInteractiveServerComponents()` enables interactive Blazor components whose events are handled by the server.
3. `AddScoped<GameState>()` registers the game-state class with dependency injection. A Blazor Server circuit gets its own scoped instance.
4. `MapRazorComponents<App>().AddInteractiveServerRenderMode()` maps the root Razor component and enables Interactive Server rendering.
5. `App.razor` renders the HTML document and loads `blazor.web.js`.
6. `Routes.razor` chooses `Home.razor` for `/`.
7. The Home page renders the Board component.

## 3. How one move travels through the application

1. The player clicks a numbered column arrow in `Board.razor`.
2. Blazor's `@onclick` event calls `PlayPiece(column)` in the component.
3. The component asks `GameState.TryPlayPiece` to apply the move.
4. `GameState` checks the column number, game-over state and column capacity.
5. It searches from the bottom row upward for the first empty cell.
6. It places the current player's number in that cell and adds a `MoveRecord` to the move list.
7. It checks the horizontal, vertical and diagonal directions for four or more connected counters.
8. It sets a winner or a draw when the game ends.
9. Blazor re-renders the component from the updated state. The board, turn indicator, result and Move Ledger update together.

## 4. Understanding the board coordinates

The internal board has six rows and seven columns. C# arrays are zero-indexed:

- internal column `0` is the user's column `1`;
- internal column `6` is the user's column `7`;
- internal row `0` is the top row;
- internal row `5` is the bottom row.

The landing row stored in a `MoveRecord` is deliberately displayed from the bottom, so `LandingRow = 1` means the counter landed in the bottom row and `LandingRow = 6` means it landed in the top row.

## 5. How the win checker works

After a counter is placed, the service starts at that newly placed counter and checks four direction vectors:

- `(0, 1)` — horizontal;
- `(1, 0)` — vertical;
- `(1, 1)` — one diagonal slope;
- `(1, -1)` — the other diagonal slope.

For each direction, it counts consecutive counters of the same player on both sides of the new counter. If the combined line contains at least four, the player wins. This avoids checking unrelated parts of the board after every move. The winning cells are remembered so the UI can outline them.

If no player wins and all 42 moves have been placed, the game is a draw.

## 6. How the additional Move Ledger works

`MoveRecord.cs` defines four values: `MoveNumber`, `Player`, `Column`, and `LandingRow`. `GameState` adds a record only after a valid placement. The Board component reads `State.Moves` and renders the list. An invalid move does not alter the board or the record list. `ResetBoard()` clears the board, the list, the winner, the draw flag and the winning cells.

## 7. Why there are component colour parameters

The Board component exposes three `[Parameter]` properties: `BoardColor`, `Player1Color`, and `Player2Color`. `Home.razor` supplies the custom colours when it uses `<Board ... />`. `Board.razor` converts each typed `System.Drawing.Color` into a CSS hexadecimal value and passes it through CSS custom properties. This follows the learning objective in Microsoft's parameter-customisation exercise.

The visual direction is **The Vellum Game Room** rather than a standard bright blue dashboard: warm paper background, deep pine board, muted terracotta for Player 1 and aged gold for Player 2. The palette is centralised through parameters and CSS variables so it can be adjusted without changing the game rules.

## 8. Why the game service is Scoped

The Microsoft tutorial's sample exercise shows a Singleton registration. This project uses Scoped instead. With Interactive Server, scoped services are associated with a user's circuit. This matters because `GameState` contains mutable game data. A process-wide Singleton could cause unrelated browser visitors to share and overwrite the same match state. Scoped service lifetime gives each interactive browser circuit its own game.

## 9. What the project deliberately does not do

- It does not connect two separate browsers over the internet. The two players take turns on the same browser session/device.
- It does not save games to a database. Starting a new game or refreshing the circuit creates a fresh game.
- It does not use artificial intelligence or a computer opponent.
- It does not claim that a Microsoft Learn assessment was completed in your account.
- It does not claim a YouTube video or GitHub repository has been created for you.

Those limits keep the application focused on the assignment's two-player game and the additional Move Ledger.
