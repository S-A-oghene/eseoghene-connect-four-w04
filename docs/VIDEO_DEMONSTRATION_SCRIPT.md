# W04 video demonstration — recording guide and speaking outline

The assignment requires a video of the running application in which **you demonstrate and explain, in your own voice, the additional feature**. This document is a preparation aid. It is not a substitute for recording your own screen and voice.

## Recommended recording length

Aim for approximately 2–3 minutes. The goal is to clearly show the complete game and prove that your extra feature works. Do not record only the source code or a static screenshot.

## Prepare the application

1. Run the application using the commands in `BEGINNER_GUIDE.md`.
2. Open the actual localhost URL printed by `dotnet run`.
3. Maximise the browser window. Keep the board and Move Ledger visible together.
4. Click **New game** so the demonstration starts with an empty board.
5. Check that your microphone works and the application is responsive.

## Suggested recording sequence

| Approx. time | What to show | What to explain in your own words |
|---|---|---|
| 0:00–0:20 | Show the application title, board and two player indicators. | Introduce yourself and say this is your W04 CSE 325 Connect Four application built with Blazor and C#. |
| 0:20–0:45 | Point out the six rows, seven columns and column drop buttons. Make one move for each player. | Explain that players take turns and the counter falls to the lowest available cell in the selected column. |
| 0:45–1:20 | Continue playing. Keep the Move Ledger visible as it adds records. | Explain your additional feature: it records each successful move, its move number, player, chosen column and landing row. |
| 1:20–1:50 | Finish a horizontal win using columns `1, 7, 2, 7, 3, 6, 4` from a clean board. | Explain that four connected counters horizontally, vertically or diagonally wins. Show the winner announcement and highlighted line. |
| 1:50–2:15 | Show that further drop buttons are disabled, then click **New game**. | Explain that a finished game cannot accept further moves and the reset control starts a clean game and clears the move history. |
| 2:15–2:30 | Show the move ledger empty again and close. | Summarise what you learned about Blazor components, state, event handling, dependency injection and CSS parameters. |

## Natural speaking outline (adapt this to your own words)

You may use this outline to prepare, but speak naturally and truthfully:

> Hello, my name is Eseoghene. This is my Week 04 Connect Four assignment for CSE 325. I built it as an ASP.NET Core Blazor application using C#.
>
> The game has seven columns and six rows. Player 1 starts, and the two players take turns. When I choose a column, the counter drops into the lowest available position. The goal is to connect four counters horizontally, vertically, or diagonally.
>
> My additional feature is the Move Ledger on the right. Each time a valid move is played, the ledger records the move number, which player moved, the selected column and the row where the counter landed. You can see it updating as I make moves. It does not record an invalid move, and the history is cleared when I start a new game.
>
> Here Player 1 has connected four counters, so the application announces the winner and stops accepting more moves. I can use New game to reset the board and play again. Thank you.

Do not claim that a feature works if you have not run and tested it. Do not pretend to have personally completed a Microsoft Learn unit unless you have done so in your Learn account.

## Recording on Windows 11

### Option A: Snipping Tool screen recording

1. Open the application in Edge or Chrome.
2. Open Snipping Tool from the Windows Start menu.
3. Select **Record** (video camera icon), then **New**.
4. Drag to select the browser area containing the game and ledger.
5. Start recording and follow the sequence above. Check microphone availability in Windows sound settings; Snipping Tool capabilities vary by Windows build.
6. Stop recording and save the video file.
7. Play the saved file from beginning to end. Confirm that the browser content and your voice are clear.

### Option B: OBS Studio

Use OBS Studio from https://obsproject.com/ if Snipping Tool cannot record the microphone and screen together. Add a Display Capture or Window Capture source and a microphone input source. Make a short test recording first. Avoid showing private messages, passwords, tokens or unrelated personal information.

## Upload to YouTube

1. Sign into your own YouTube account.
2. Select **Create → Upload video**.
3. Choose the final recording.
4. Give it a descriptive title such as `CSE 325 W04 — Blazor Connect Four — Eseoghene`.
5. Add a short description mentioning the game and Move Ledger feature.
6. Under Visibility, choose **Unlisted** (or Public if you prefer and course policy permits).
7. Complete the upload and wait for processing to finish.
8. Copy the video URL.
9. Open the URL in a private/incognito browser window to verify that it plays without requiring your account. Unlisted means viewers with the link can watch; it is not listed publicly in YouTube search.
10. Paste the video URL into the correct Canvas field.

You must perform the recording and upload from your own device/accounts. This package cannot create a genuine recording of your voice or upload it to your YouTube account.
