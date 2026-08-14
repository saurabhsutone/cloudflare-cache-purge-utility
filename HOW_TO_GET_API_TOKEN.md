# Cloudflare API Token Setup

This utility should be used with a **scoped API Token**, not a Global API Key.

## 1. Find the Zone ID

1. Sign in to the Cloudflare dashboard.
2. Open the target zone.
3. Open the zone overview page.
4. Locate the **Zone ID** in the API section.
5. Copy the 32-character Zone ID.

## 2. Create a dedicated token

Create a custom API token with the minimum permission needed by this application:

- **Cache Purge**

Scope the token to the **specific zone** instead of all zones whenever possible.

Optional hardening:

- Restrict the token by client IP address if your operating environment has a stable egress IP.
- Set an expiration date where operationally appropriate.
- Rotate the token according to your organization's credential policy.

## 3. Store the token safely

Cloudflare displays a newly created token only at creation time. Store it in your organization's approved secret-management process.

When entering it into the Windows application, the saved configuration is protected with Windows DPAPI for the current Windows user.

### Important

Do not:

- use a Global API Key
- commit tokens to Git
- paste real tokens into GitHub Issues, pull requests, screenshots, or logs
- share generated cURL commands containing the real token

Official references:

- https://developers.cloudflare.com/api/resources/cache/methods/purge/
- https://developers.cloudflare.com/fundamentals/api/reference/permissions/
