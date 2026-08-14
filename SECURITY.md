# Security Policy

## Supported versions

Security fixes are intended for the latest version on the default branch.

## Reporting a vulnerability

Please do not publish sensitive security details in a public GitHub issue.

Contact the repository maintainer privately using the security contact configured for the repository. Include:

- affected version/commit
- affected component
- reproduction steps
- security impact
- suggested mitigation, if known

Do not include live Cloudflare API tokens, credentials, customer data, or other secrets in a report.

## Credential handling

This application handles Cloudflare API tokens. Users should:

1. Create a dedicated API Token with the minimum required permission.
2. Restrict it to the required zone.
3. Avoid committing secrets to source control.
4. Rotate/revoke tokens if accidental exposure occurs.

The Windows native application uses Windows DPAPI with `DataProtectionScope.CurrentUser` for saved configurations. This is intended to protect the configuration from casual disclosure and other Windows users; it is not a replacement for an enterprise secrets-management platform.
