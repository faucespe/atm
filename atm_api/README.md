# ATM API

## Requirements

- .NET 11 SDK
- Visual Studio 2026 (latest update) or any terminal

## Run

```bash
dotnet run --project atm_api
```
You can also run the project from VS 2026.

## Scaffold DbContext (only if the schema changed)

Visual Studio -> Tools -> NuGet Package Manager -> *Package Manager Console*:
```powershell
.\DbScaffold.ps1
```

## Troubleshooting

Build fails with `MSB4018`: close Visual Studio, delete `atm_api/bin` and `atm_api/obj`, and run again.