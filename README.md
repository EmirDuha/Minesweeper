# 💣 Minesweeper

A classic Minesweeper clone with a custom UI, built with C# and Windows Forms.
This was my first C# project.

---

## ✨ Features

- **Custom fields:** choose a field size from 10×10 to 30×30 and set your own number of mines
- **Live game info:** the game panel shows a timer, a move counter and the number of flags you have left
- **Flags:** right-click to mark the tiles you think hide a mine
- **Quick restart:** start a new round with one click after a win or a loss
- **Scoreboard:** your score is saved under your name, and the top 10 players are listed

---

## ⬇️ Download & Play

1. Go to the [**Releases**](https://github.com/EmirDuha/Minesweeper/releases) page.
2. Download `Minesweeper.exe` from the latest release.
3. Put it in its own folder and run it. The scoreboard is saved as `scores.txt` in that folder.

> Windows only. If Windows SmartScreen shows a warning, click **More info → Run anyway**. It appears because the app isn't signed.

---

## 🎮 How to Play

**Setting up a game**

Fill in each box and press **Enter** to confirm it. A green check means the value is valid.

| Field | Rule |
|---|---|
| Name | Any name; it is used on the scoreboard |
| Field size | Between **10** and **30** |
| Mine number | At least **10** and fewer than size × size. Enter the field size first. |

Then press **Start**.

**Controls**

| Action | Input |
|---|---|
| Open a tile | Left click |
| Place / remove a flag | Right click |

**Winning and scoring**

- Open every tile that doesn't hide a mine to win. Clicking a mine ends the game with no score.
- Score = **correctly placed flags × 1000 ÷ seconds played**. More correct flags and a faster finish give a higher score.
- Only your best score is kept on the scoreboard.

---

## 🛠️ Build from Source

**Requirements**

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), or Visual Studio 2022 with the **.NET desktop development** workload

**Visual Studio**

1. Clone the repository:
   ```
   git clone https://github.com/EmirDuha/Minesweeper.git
   ```
2. Open `MINESWEEPER GAME.sln`. Open the `.sln` file itself, not the folder.
3. Press **F5**.

**Command line**

```
git clone https://github.com/EmirDuha/Minesweeper.git
cd Minesweeper
dotnet run --project Minesweeper
```

**Making a standalone .exe**

```
dotnet publish Minesweeper -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The output is written to `Minesweeper/bin/Release/net8.0-windows/win-x64/publish/Minesweeper.exe` and runs without .NET installed.

---

## 📁 Project Structure

```
Minesweeper/
├── Program.cs        # Entry point
├── Form1.cs          # Main menu (name, field size, mine number)
├── Form2.cs          # Game window (grid, timer, counters)
├── Form3.cs          # Scoreboard
├── Game.cs           # Game logic: grid, mines, win check, scoring, scoreboard file
├── Properties/       # Embedded resources (flag & mine images)
└── Resources/        # Image assets
```

---

## 🔧 Built With

- **C#** / **.NET 8**
- **Windows Forms**
- **Visual Studio 2022**
