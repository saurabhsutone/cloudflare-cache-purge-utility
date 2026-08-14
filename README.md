# Cloudflare Cache Purge Utility

A lightweight Windows desktop utility for **targeted Cloudflare cache purging**, cache-status inspection, and cURL command generation.

The project includes:

- **Windows Native** — .NET 8 WinForms application; recommended for Windows administrators.
- **Python Version** — Tkinter-based reference implementation that can run from source and can be packaged with PyInstaller.

> **Security:** Use a scoped Cloudflare API Token. Do **not** use your Global API Key.

## Features

- Purge a specific URL from Cloudflare cache.
- Purge the entire zone cache with an explicit confirmation.
- Inspect `CF-Cache-Status`, `Age`, `CF-Ray`, `Cache-Control`, and `Content-Type`.
- Generate a Windows CMD-compatible cURL command.
- Store multiple zone configurations in the Windows native version.
- Encrypt saved Windows configuration data with Windows DPAPI for the current user.
- No Cloudflare credentials are sent anywhere except directly to the Cloudflare API.
- Fail safely on API errors and rate limiting.

## Architecture

```text
CloudflareCachePurge/
├── Windows-Native/          # .NET 8 WinForms application
├── Python-Version/          # Python/Tkinter implementation
├── .github/workflows/       # CI for tests and Windows build
├── HOW_TO_GET_API_TOKEN.md  # Cloudflare token setup
├── SECURITY.md              # Security guidance
├── CONTRIBUTING.md          # Contribution guide
└── CloudflareCachePurge.sln
```

## Quick Start — Windows Native

### Requirements

- Windows 10/11
- .NET 8 SDK
- Internet access to `api.cloudflare.com`
- A Cloudflare API Token with only the permissions required for cache purge

### Build

```powershell
dotnet restore CloudflareCachePurge.sln
dotnet build CloudflareCachePurge.sln -c Release
```

To publish a self-contained Windows executable:

```powershell
dotnet publish .\Windows-Native\CloudflareCachePurgeNative.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true
```

The published executable will be under:

```text
Windows-Native\bin\Release\net8.0-windows\win-x64\publish\
```

## Quick Start — Python

Requirements:

- Python 3.10+
- Tkinter
- Windows/macOS/Linux

Create a virtual environment:

```powershell
cd Python-Version
py -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements-dev.txt
python app.py
```

Run tests:

```powershell
pytest -q
```

For a Windows executable:

```powershell
pyinstaller --onefile --windowed --name CloudflareCachePurge app.py
```

## Cloudflare API

The utility uses the Cloudflare zone-level cache purge endpoint:

`POST /zones/{zone_id}/purge_cache`

Supported operations currently exposed by the application are:

- purge by URL
- purge everything

Cloudflare also supports purge by cache tag, hostname, and prefix through the same API family; these are intentionally not exposed by this version.

Official documentation:

- [Purge Cached Content](https://developers.cloudflare.com/api/resources/cache/methods/purge/)
- [Purge cache](https://developers.cloudflare.com/cache/how-to/purge-cache/)
- [API token permissions](https://developers.cloudflare.com/fundamentals/api/reference/permissions/)

## API Token Permissions

Create a dedicated token with the minimum required permission:

- **Cache Purge**

Restrict the token to the specific zone whenever possible.

See [`HOW_TO_GET_API_TOKEN.md`](HOW_TO_GET_API_TOKEN.md).

## Security Notes

- Never commit API tokens, Zone IDs belonging to sensitive environments, screenshots containing secrets, or local configuration files.
- The application does not require a Global API Key.
- The Windows version encrypts saved configuration with DPAPI using the current Windows user context.
- Treat the generated cURL command as sensitive because it contains the API token.
- The cache-status check makes a direct HTTP request to the URL you enter; it may follow redirects.

See [`SECURITY.md`](SECURITY.md).

## Repository Hygiene

Generated binaries and build output are intentionally excluded from Git:

- `bin/`
- `obj/`
- `build/`
- `dist/`
- `*.exe`
- Python virtual environments
- Python bytecode/cache
- local configuration files

Use **GitHub Releases** for distributing compiled `.exe` files rather than committing binaries to the main source repository.

## License

MIT — see [`LICENSE`](LICENSE).
