# Changelog

## 1.1.0 — GitHub-ready cleanup

- Removed generated build output and compiled binaries from the source repository.
- Added a .NET 8 Windows project and solution file.
- Added GitHub Actions CI for Python tests and the native Windows build.
- Added a manual workflow for Windows release artifacts.
- Improved JSON handling in the native API client.
- Improved Windows configuration serialization and moved the encrypted config under `%LOCALAPPDATA%`.
- Improved Python URL/domain validation.
- Improved cURL JSON escaping.
- Added security, contribution, license, and GitHub issue-template files.

### Configuration migration

The native version now stores its encrypted configuration under:

`%LOCALAPPDATA%\CloudflareCachePurge\config.dat`

The previous desktop `cloudflare_config.dat` format is not automatically migrated. Re-enter saved configurations after upgrading.
