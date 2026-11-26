# W04 final completion and submission checklist

## A. Application build — 10-point criterion

- [ ] .NET 10 SDK installed (`dotnet --list-sdks`).
- [ ] `dotnet restore .\ConnectFour\ConnectFour.csproj` completes.
- [ ] `dotnet build .\ConnectFour\ConnectFour.csproj` ends with `Build succeeded` and no errors.
- [ ] `dotnet run --project .\ConnectFour\ConnectFour.csproj` starts successfully.
- [ ] Browser opens the exact localhost URL printed in the terminal.
- [ ] Board displays 6 rows and 7 columns (42 empty cells at start).
- [ ] Player 1 is first; turns alternate after valid moves.
- [ ] Each counter falls to the lowest available cell in its selected column.
- [ ] Horizontal win works.
- [ ] Vertical win works.
- [ ] Diagonal win works in both slopes.
- [ ] A full column is disabled and does not accept another counter.
- [ ] A game over prevents additional moves.
- [ ] A full board without a winner produces a draw.
- [ ] Winner is announced and winning counters are highlighted.
- [ ] New game clears board, result, error and move history.
- [ ] Included console logic checks complete with no failures.
- [ ] Video shows the running application, not only source code.

## B. Additional feature — 3-point criterion

- [ ] Move Ledger appears alongside the board.
- [ ] Each successful drop adds exactly one history row.
- [ ] Each row displays move number, player, column and landing row.
- [ ] Rejected moves are not added.
- [ ] New game clears the ledger.
- [ ] The video visibly demonstrates the ledger changing as moves are played.
- [ ] The video explains the feature in the student's own voice.

## C. Official course learning activity

- [ ] Completed all eight units in Microsoft's Build a Connect Four game with Blazor module.
- [ ] Completed the module assessment while signed into Microsoft Learn, if the course requires the Learn pass designation.
- [ ] Reviewed the mapping in `docs/TUTORIAL_MAPPING.md`.

## D. GitHub repository

- [ ] Created a new **public** repository in the student's GitHub account.
- [ ] Pushed all source and documentation.
- [ ] Confirmed `ConnectFour`, `tests`, `docs`, `scripts` and `.github` are visible on GitHub.
- [ ] Checked GitHub Actions build outcome.
- [ ] Copied and verified the repository URL.

## E. Video and Canvas submission

- [ ] Recorded the running application and the Move Ledger in the student's own voice.
- [ ] Checked audio and screen visibility by playing the saved recording.
- [ ] Uploaded the video to YouTube as Unlisted or Public.
- [ ] Waited for processing to finish.
- [ ] Tested the video URL in an incognito/private browser window.
- [ ] Submitted the public GitHub repository URL in Canvas.
- [ ] Submitted the YouTube video URL in Canvas.
- [ ] Checked Canvas's exact field names and confirmed submission was saved before the availability closes.

## Truthful status record

Do not mark an item complete until you have performed it. Creating this ZIP does not by itself complete the Microsoft Learn module in your account, publish a GitHub repository, record your voice/screen, upload a YouTube video or submit Canvas.
