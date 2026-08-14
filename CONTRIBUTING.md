# Contributing

Thanks for helping improve the Cloudflare Cache Purge Utility.

## Before submitting a pull request

- Keep changes focused.
- Do not commit credentials, customer data, generated binaries, or local configuration.
- Add or update tests for Python changes.
- Verify the Windows native project builds successfully for Windows changes.
- Update documentation when behavior changes.

## Development

### Python

```powershell
cd Python-Version
py -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements-dev.txt
pytest -q
```

### Windows Native

```powershell
dotnet restore CloudflareCachePurge.sln
dotnet build CloudflareCachePurge.sln -c Release
```

## Pull requests

Please describe:

- what changed
- why it changed
- how it was tested
- any security or compatibility considerations
