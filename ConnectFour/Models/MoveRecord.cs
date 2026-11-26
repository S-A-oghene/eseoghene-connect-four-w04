namespace ConnectFour.Models;

/// <summary>A readable record of one successful counter drop.</summary>
public sealed record MoveRecord(int MoveNumber, int Player, int Column, int LandingRow);
