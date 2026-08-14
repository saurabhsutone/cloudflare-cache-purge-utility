# Python Version

The Python implementation is a small Tkinter desktop client for targeted Cloudflare cache operations.

## Requirements

- Python 3.10+
- Tkinter
- Internet access to `api.cloudflare.com`

## Run from source

```powershell
py -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements-dev.txt
python app.py
```

## Test

```powershell
pytest -q
```

## Build a Windows executable

```powershell
pyinstaller --onefile --windowed --name CloudflareCachePurge app.py
```

The executable is created in `dist/`. Build output is intentionally ignored by Git.

## Security

The Python version keeps the API token in application memory while it is running. It does not persist the token to a configuration file.

The Windows native version has separate encrypted configuration storage using Windows DPAPI.

Never commit:

- API tokens
- `.env` files
- screenshots containing credentials
- generated cURL commands containing live credentials

## Cloudflare API

The application calls:

```text
POST https://api.cloudflare.com/client/v4/zones/{zone_id}/purge_cache
```

The token should be scoped to the required zone with the **Cache Purge** permission.

See the repository-level [`HOW_TO_GET_API_TOKEN.md`](../HOW_TO_GET_API_TOKEN.md) for setup guidance.
