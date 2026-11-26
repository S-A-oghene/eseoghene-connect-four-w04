using ConnectFour.Services;

var passed = 0;
var failed = 0;

void Check(string name, Action test)
{
    try
    {
        test();
        Console.WriteLine($"[PASS] {name}");
        passed++;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[FAIL] {name}: {ex.Message}");
        failed++;
    }
}

void Play(GameState game, params int[] columns)
{
    foreach (var column in columns)
    {
        if (!game.TryPlayPiece(column, out _, out var error))
            throw new InvalidOperationException($"Move in column {column + 1} failed: {error}");
    }
}

Check("New game starts empty with Player 1", () =>
{
    var game = new GameState();
    Assert(game.MoveCount == 0, "Move count should be zero.");
    Assert(game.PlayerTurn == 1, "Player 1 should start.");
    Assert(!game.IsGameOver, "New game should be active.");
    for (var row = 0; row < GameState.RowCount; row++)
        for (var col = 0; col < GameState.ColumnCount; col++)
            Assert(game.GetCell(row, col) == 0, "All cells should be empty.");
});

Check("Counters fall to the lowest open row and turns alternate", () =>
{
    var game = new GameState();
    Play(game, 3, 3, 3);
    Assert(game.GetCell(5, 3) == 1, "First counter should be at bottom.");
    Assert(game.GetCell(4, 3) == 2, "Second counter should stack above it.");
    Assert(game.GetCell(3, 3) == 1, "Third counter should stack above second.");
    Assert(game.PlayerTurn == 2, "Player 2 should be next.");
    Assert(game.Moves[1].LandingRow == 2, "Ledger row number should be counted from bottom.");
});

Check("Horizontal four-in-a-row wins", () =>
{
    var game = new GameState();
    Play(game, 0, 6, 1, 6, 2, 5, 3);
    Assert(game.Winner == 1, "Player 1 should win horizontally.");
    Assert(game.IsGameOver, "Game should end after a win.");
    Assert(game.IsWinningCell(5, 0) && game.IsWinningCell(5, 3), "Winning line should be marked.");
});

Check("Vertical four-in-a-row wins", () =>
{
    var game = new GameState();
    Play(game, 2, 0, 2, 0, 2, 0, 2);
    Assert(game.Winner == 1, "Player 1 should win vertically.");
});

Check("Diagonal down-right four-in-a-row wins", () =>
{
    var game = new GameState();
    Play(game, 3, 1, 1, 6, 1, 4, 5, 6, 5, 1, 0, 5, 0, 2, 6, 1, 5, 0, 2, 2, 0);
    Assert(game.Winner == 1, "Player 1 should win on a down-right diagonal.");
});

Check("Diagonal down-left four-in-a-row wins", () =>
{
    var game = new GameState();
    Play(game, 6, 4, 0, 3, 6, 4, 5, 6, 6, 6, 6, 5, 0, 4, 5, 2, 5, 0, 2, 0, 1, 5, 5, 3, 4, 2, 0, 0, 3);
    Assert(game.Winner == 1, "Player 1 should win on a down-left diagonal.");
});


Check("Player 2 can win when Player 1 does not block the line", () =>
{
    var game = new GameState();
    Play(game, 6, 0, 6, 1, 5, 2, 4, 3);
    Assert(game.Winner == 2, "Player 2 should win horizontally.");
});

Check("A full board with no four-in-a-row is a draw", () =>
{
    var game = new GameState();
    Play(game, 5, 3, 2, 3, 1, 5, 3, 1, 0, 1, 4, 1, 2, 5, 0, 5, 6, 6, 2, 0, 6, 0, 4, 2, 3, 0, 3, 4, 2, 3, 2, 6, 0, 4, 1, 1, 5, 4, 4, 5, 6, 6);
    Assert(game.IsDraw, "The full board should be declared a draw.");
    Assert(game.MoveCount == 42, "A draw should contain 42 successful moves.");
    Assert(game.Winner is null, "A draw should not assign a winner.");
});

Check("Invalid column numbers are safely rejected", () =>
{
    var game = new GameState();
    var accepted = game.TryPlayPiece(7, out _, out var error);
    Assert(!accepted, "Column index 7 is outside the zero-based 0–6 range.");
    Assert(error.Contains("1 to 7"), "The error should explain valid user-facing columns.");
    Assert(game.MoveCount == 0, "Invalid move must not change state.");
});

Check("Full columns reject another move without corrupting the board", () =>
{
    var game = new GameState();
    Play(game, 0, 0, 0, 0, 0, 0);
    var before = game.MoveCount;
    var accepted = game.TryPlayPiece(0, out _, out var error);
    Assert(!accepted, "A seventh counter in the full column must be rejected.");
    Assert(error.Contains("full", StringComparison.OrdinalIgnoreCase), "The error should explain that the column is full.");
    Assert(game.MoveCount == before, "Rejected move must not be added to move history.");
});

Check("Moves after a win are rejected", () =>
{
    var game = new GameState();
    Play(game, 0, 6, 1, 6, 2, 5, 3);
    var accepted = game.TryPlayPiece(4, out _, out var error);
    Assert(!accepted, "A finished game must not accept another move.");
    Assert(error.Length > 0, "An explanation should be returned.");
});

Check("Reset clears board, turn, winner, and move ledger", () =>
{
    var game = new GameState();
    Play(game, 0, 6, 1, 6, 2, 5, 3);
    game.ResetBoard();
    Assert(game.MoveCount == 0, "Move history should be empty.");
    Assert(game.Winner is null, "Winner should be cleared.");
    Assert(game.PlayerTurn == 1, "Player 1 should start after reset.");
    Assert(game.GetCell(5, 0) == 0, "Board cells should be empty after reset.");
});

Console.WriteLine();
Console.WriteLine($"Logic checks: {passed} passed, {failed} failed.");
return failed == 0 ? 0 : 1;

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
