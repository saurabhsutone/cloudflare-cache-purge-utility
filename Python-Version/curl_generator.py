import json


def generate_curl_command(zone_id: str, api_token: str, url: str) -> str:
    """Generate a Windows CMD-compatible cURL command for a single URL purge."""
    if not zone_id or not api_token or not url:
        return ""

    payload = json.dumps({"files": [url]}, separators=(",", ":"))
    escaped_payload = payload.replace('"', r'\"')

    return (
        f'curl "https://api.cloudflare.com/client/v4/zones/{zone_id}/purge_cache" ^\n'
        f'  --request POST ^\n'
        f'  --header "Authorization: Bearer {api_token}" ^\n'
        f'  --header "Content-Type: application/json" ^\n'
        f'  --data "{escaped_payload}"'
    )


def generate_sanitized_curl_preview(zone_id: str, url: str) -> str:
    """Generate a cURL preview with the API token replaced by a placeholder."""
    return generate_curl_command(zone_id, "<API_TOKEN>", url)
