# Windows Quick Start

## 1. Install (once)

Open **PowerShell** and run:

```powershell
winget install Microsoft.DotNet.SDK.8
winget install Git.Git
```

Close and reopen PowerShell, then check:

```powershell
dotnet --version
git --version
```

You also need an up-to-date graphics driver (OpenGL 3.3). Nothing else: OpenTK downloads automatically.

Optional: `winget install Microsoft.VisualStudioCode` (with the "C# Dev Kit" extension) to edit the code.

## 2. Clone and run

```powershell
git clone https://github.com/<leader-username>/SpongeBobBurgerCatcher.git
cd SpongeBobBurgerCatcher
dotnet run
```

Press **Enter** to play. Controls: Left/Right (or A/D), Space = pause, R = restart, +/- = speed, Esc = exit.