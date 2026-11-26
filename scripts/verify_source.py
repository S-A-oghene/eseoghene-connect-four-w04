from pathlib import Path
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / "ConnectFour"

game_state = (PROJECT / "Services/GameState.cs").read_text(encoding="utf-8")
board = (PROJECT / "Components/Board.razor").read_text(encoding="utf-8")
model = (PROJECT / "Models/MoveRecord.cs").read_text(encoding="utf-8")
program = (PROJECT / "Program.cs").read_text(encoding="utf-8")

checks = {
    "Blazor app project exists": (PROJECT / "ConnectFour.csproj").is_file(),
    ".NET 10 target framework": 'net10.0' in (PROJECT / "ConnectFour.csproj").read_text(encoding="utf-8"),
    "project XML is well-formed": True,
    "Interactive Server components configured": "AddInteractiveServerComponents" in program,
    "per-user scoped game state registered": "AddScoped<GameState>" in program,
    "Home page route exists": '@page "/"' in (PROJECT / "Components/Pages/Home.razor").read_text(encoding="utf-8"),
    "reusable Board Razor component exists": (PROJECT / "Components/Board.razor").is_file(),
    "six-row seven-column board dimensions": "RowCount = 6" in game_state and "ColumnCount = 7" in game_state,
    "gravity implemented": "while (landingRow >= 0" in game_state,
    "horizontal vertical and both diagonal directions checked": all(x in game_state for x in ["(0, 1)", "(1, 0)", "(1, 1)", "(1, -1)"]),
    "win and draw states present": "public int? Winner" in game_state and "public bool IsDraw" in game_state,
    "game reset implemented": "public void ResetBoard()" in game_state,
    "colour parameters implemented": all(x in board for x in ["BoardColor", "Player1Color", "Player2Color"]),
    "Move Ledger rendered": "Move ledger" in board,
    "move ledger captures player column and landing row": all(x in model for x in ["Player", "Column", "LandingRow"]),
    "console regression project exists": (ROOT / "tests/ConnectFour.LogicChecks/Program.cs").is_file(),
    "Microsoft tutorial mapping exists": (ROOT / "docs/TUTORIAL_MAPPING.md").is_file(),
    "video recording guide exists": (ROOT / "docs/VIDEO_DEMONSTRATION_SCRIPT.md").is_file(),
    "public GitHub guide exists": (ROOT / "docs/GITHUB_SUBMISSION.md").is_file(),
    "rubric checklist exists": (ROOT / "docs/FINAL_CHECKLIST.md").is_file(),
    "GitHub Actions build workflow exists": (ROOT / ".github/workflows/build.yml").is_file(),
}

try:
    ET.parse(PROJECT / "ConnectFour.csproj")
except (ET.ParseError, OSError):
    checks["project XML is well-formed"] = False

failed = [name for name, passed in checks.items() if not passed]
for name, passed in checks.items():
    print(f"[{'PASS' if passed else 'FAIL'}] {name}")
print(f"\nStatic source/package checks: {len(checks)-len(failed)}/{len(checks)} passed.")
if failed:
    sys.exit(1)
print("NOTE: static checks are not a C# compilation, live browser test, GitHub CI run, or YouTube upload.")
