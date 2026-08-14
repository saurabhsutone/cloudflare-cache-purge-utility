from validators import is_valid_domain, is_valid_zone_id, is_valid_api_token, is_valid_url


def test_is_valid_domain():
    assert is_valid_domain("example.com")
    assert is_valid_domain("sub.example.com")
    assert is_valid_domain("example.com.")
    assert not is_valid_domain("https://example.com")
    assert not is_valid_domain("localhost")
    assert not is_valid_domain("")


def test_is_valid_zone_id():
    assert is_valid_zone_id("023e105f4ecef8ad9ca31a8372d0c353")
    assert not is_valid_zone_id("023e105f4ecef8ad9ca31a8372d0c35")
    assert not is_valid_zone_id("023e105f4ecef8ad9ca31a8372d0c35z")
    assert not is_valid_zone_id("")


def test_is_valid_api_token():
    assert is_valid_api_token("abcdefghijklmnopqrstuvwxyz1234567890ABCD")
    assert not is_valid_api_token("short")
    assert not is_valid_api_token("token with spaces")
    assert not is_valid_api_token("")


def test_is_valid_url():
    assert is_valid_url("https://example.com/image.png")
    assert is_valid_url("http://example.com/image.png")
    assert not is_valid_url("example.com/image.png")
    assert not is_valid_url("ftp://example.com/image.png")
    assert not is_valid_url("https://user:pass@example.com/")
    assert not is_valid_url("")
