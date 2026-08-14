from curl_generator import generate_curl_command, generate_sanitized_curl_preview


def test_generate_curl_command():
    zone_id = "023e105f4ecef8ad9ca31a8372d0c353"
    token = "abcdefghijklmnopqrstuvwxyz1234567890ABCD"
    url = "https://example.com/style.css"

    curl = generate_curl_command(zone_id, token, url)

    assert f"zones/{zone_id}/purge_cache" in curl
    assert f"Bearer {token}" in curl
    assert r'\"files\":[\"https://example.com/style.css\"]' in curl
    assert "^" in curl


def test_generate_curl_escapes_json():
    curl = generate_curl_command(
        "023e105f4ecef8ad9ca31a8372d0c353",
        "token12345678901234567890",
        'https://example.com/a"b.css',
    )
    assert r'a\\"b.css' in curl


def test_generate_sanitized_curl_preview():
    zone_id = "023e105f4ecef8ad9ca31a8372d0c353"
    url = "https://example.com/style.css"

    preview = generate_sanitized_curl_preview(zone_id, url)

    assert f"zones/{zone_id}/purge_cache" in preview
    assert "<API_TOKEN>" in preview
    assert "abcdefghijklmnopqrstuvwxyz1234567890ABCD" not in preview
