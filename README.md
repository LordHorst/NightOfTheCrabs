# Night of the Crabs

An old-school text adventure inspired by Guy N. Smith's novel *Night of the Crabs*. You play Clifford “Cliff” Davenport, a botanist and devoted pipe smoker, who sets out to investigate the disappearance of his nephew Ian and Ian's girlfriend Julie, who is also Cliff's assistant.

Follow the trail to the Welsh coast, explore, talk to the people you meet, and decide what to do as the mystery unfolds.

## Requirements

- The project targets **.NET 9**. Install the .NET 9 SDK to build and run it from source: [Download .NET 9](https://dotnet.microsoft.com/en-us/download/dotnet/9.0). The SDK includes the runtime.
- Git is needed to clone the repository. Alternatively, download the repository as a ZIP from GitHub.
- A graphical desktop session is required for the GUI. The game uses [Avalonia UI](https://avaloniaui.net/); its NuGet packages are restored automatically.
- To use the console version, run it from a terminal.

> **Note:** .NET 9 is end-of-life and no longer receives support or security updates. It is the target required by the current project; see Microsoft's [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) for supported releases.

## Linux

Install the [.NET 9 SDK for Linux](https://learn.microsoft.com/dotnet/core/install/linux), then clone the repository and enter its directory:

```sh
git clone https://github.com/LordHorst/NightOfTheCrabs.git
cd NightOfTheCrabs
dotnet restore
dotnet run --project NightOfTheCrabs
```

For the console version, run:

```sh
dotnet run --project NightOfTheCrabs -- --console
```

Launch the GUI from a Linux desktop session. The console version can also run on a headless system.

## Windows

Install the [.NET 9 SDK for Windows](https://learn.microsoft.com/dotnet/core/install/windows), then run these commands in PowerShell or Windows Terminal:

```powershell
git clone https://github.com/LordHorst/NightOfTheCrabs.git
cd NightOfTheCrabs
dotnet restore
dotnet run --project NightOfTheCrabs
```

To run the console version from the terminal:

```powershell
dotnet run --project NightOfTheCrabs -- --console
```

## Build

Create a Release build with:

```sh
dotnet build NightOfTheCrabs.sln --configuration Release
```

Building the game requires the .NET SDK. The SDK includes the runtime needed to run it.
