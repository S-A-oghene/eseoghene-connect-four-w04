using ConnectFour.Models;

namespace ConnectFour.Services;

/// <summary>
/// Holds the rules and current state for one Connect Four game.
/// The grid is six rows by seven columns. Row 0 is the top row.
/// This class has no dependency on Blazor markup, which keeps game rules testable.
/// </summary>
public sealed class GameState
{
    public const int RowCount = 6;
    public const int ColumnCount = 7;

    public enum WinState { NoWinner = 0, Player1Wins = 1, Player2Wins = 2, Tie = 3 }

    private readonly int[,] _board = new int[RowCount, ColumnCount];
    private readonly List<MoveRecord> _moves = new();
    private readonly HashSet<(int Row, int Column)> _winningCells = new();

    public IReadOnlyList<MoveRecord> Moves => _moves;
    public int MoveCount => _moves.Count;
    public int PlayerTurn => IsGameOver ? 0 : (_moves.Count % 2) + 1;
    public int? Winner { get; private set; }
    public bool IsDraw { get; private set; }
    public bool IsGameOver => Winner.HasValue || IsDraw;

    public int GetCell(int row, int column)
    {
        ValidateCoordinates(row, column);
        return _board[row, column];
    }

    public bool IsColumnFull(int column)
    {
        if (column < 0 || column >= ColumnCount)
            throw new ArgumentOutOfRangeException(nameof(column));
        return _board[0, column] != 0;
    }

    public bool IsWinningCell(int row, int column) => _winningCells.Contains((row, column));

    /// <summary>Attempts to drop a counter. Returns false for invalid, full, or finished games.</summary>
    public bool TryPlayPiece(int column, out MoveRecord? move, out string errorMessage)
    {
        move = null;
        errorMessage = string.Empty;

        if (column < 0 || column >= ColumnCount)
        {
            errorMessage = "Choose a column from 1 to 7.";
            return false;
        }
        if (IsGameOver)
        {
            errorMessage = "This game has ended. Start a new game to play again.";
            return false;
        }
        if (IsColumnFull(column))
        {
            errorMessage = $"Column {column + 1} is full. Choose another column.";
            return false;
        }

        var landingRow = RowCount - 1;
        while (landingRow >= 0 && _board[landingRow, column] != 0)
            landingRow--;

        // A valid column cannot reach -1 because the full-column case was checked above.
        var player = PlayerTurn;
        _board[landingRow, column] = player;
        move = new MoveRecord(_moves.Count + 1, player, column + 1, RowCount - landingRow);
        _moves.Add(move);

        var line = FindWinningLine(landingRow, column, player);
        if (line.Count >= 4)
        {
            Winner = player;
            foreach (var cell in line)
                _winningCells.Add(cell);
        }
        else if (_moves.Count == RowCount * ColumnCount)
        {
            IsDraw = true;
        }

        return true;
    }

    /// <summary>Clears the board, move ledger, winner, and draw flag.</summary>
    public void ResetBoard()
    {
        Array.Clear(_board);
        _moves.Clear();
        _winningCells.Clear();
        Winner = null;
        IsDraw = false;
    }

    private List<(int Row, int Column)> FindWinningLine(int row, int column, int player)
    {
        // Check both directions along each axis, starting from the newly placed piece.
        (int Row, int Column)[] directions =
        {
            (0, 1),  // horizontal
            (1, 0),  // vertical
            (1, 1),  // diagonal down-right
            (1, -1)  // diagonal down-left
        };

        foreach (var (rowStep, columnStep) in directions)
        {
            var line = new List<(int Row, int Column)> { (row, column) };
            CollectDirection(line, row, column, player, rowStep, columnStep);
            CollectDirection(line, row, column, player, -rowStep, -columnStep);
            if (line.Count >= 4)
                return line;
        }
        return new List<(int Row, int Column)>();
    }

    private void CollectDirection(
        List<(int Row, int Column)> line,
        int startRow,
        int startColumn,
        int player,
        int rowStep,
        int columnStep)
    {
        var row = startRow + rowStep;
        var column = startColumn + columnStep;
        while (row >= 0 && row < RowCount && column >= 0 && column < ColumnCount && _board[row, column] == player)
        {
            line.Add((row, column));
            row += rowStep;
            column += columnStep;
        }
    }

    private static void ValidateCoordinates(int row, int column)
    {
        if (row < 0 || row >= RowCount)
            throw new ArgumentOutOfRangeException(nameof(row));
        if (column < 0 || column >= ColumnCount)
            throw new ArgumentOutOfRangeException(nameof(column));
    }
}
