# How to compile WinAuth

## Windows (.NET 10 SDK)

### Prerequisites

* .NET 10 SDK (https://dotnet.microsoft.com/download)

### Building

1. Before starting, make sure to backup your `%AppData%\WinAuth\winauth.xml` file or export your authenticators to prevent data loss.
2. Run `dotnet build WinAuth\WinAuth.csproj -c Release` from the repository root.
3. If successful, the executable location is `WinAuth\bin\Release\net10.0-windows\WinAuth.exe`.

The output is framework-dependent and needs the .NET 10 Desktop Runtime to run.
Use `dotnet publish WinAuth\WinAuth.csproj -c Release -r win-x64 --self-contained`
for a self-contained build that needs no runtime installed.
