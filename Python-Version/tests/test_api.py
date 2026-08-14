from unittest.mock import MagicMock
from cloudflare_api import purge_cache


def test_purge_cache_success(monkeypatch):
    mock_response = MagicMock()
    mock_response.status_code = 200
    mock_response.json.return_value = {
        "success": True,
        "result": {"id": "req-12345"},
    }

    session_mock = MagicMock()
    session_mock.post.return_value = mock_response
    monkeypatch.setattr("requests.Session", lambda: session_mock)

    success, result = purge_cache(
        "zone123", "token123", "https://example.com/style.css"
    )

    assert success is True
    assert result["http_status"] == 200
    assert result["request_id"] == "req-12345"


def test_purge_cache_failure_403(monkeypatch):
    mock_response = MagicMock()
    mock_response.status_code = 403
    mock_response.json.return_value = {
        "success": False,
        "errors": [{"code": 10000, "message": "Authentication error"}],
    }

    session_mock = MagicMock()
    session_mock.post.return_value = mock_response
    monkeypatch.setattr("requests.Session", lambda: session_mock)

    success, result = purge_cache(
        "zone123", "token123", "https://example.com/style.css"
    )

    assert success is False
    assert result["http_status"] == 403
    assert result["error_code"] == 10000
    assert result["error_message"] == "Authentication error"


def test_purge_cache_rate_limit(monkeypatch):
    mock_response = MagicMock()
    mock_response.status_code = 429
    mock_response.headers = {"Retry-After": "30"}

    session_mock = MagicMock()
    session_mock.post.return_value = mock_response
    monkeypatch.setattr("requests.Session", lambda: session_mock)

    success, result = purge_cache(
        "zone123", "token123", "https://example.com/style.css"
    )

    assert success is False
    assert result["http_status"] == 429
    assert result["retry_after"] == "30"
    assert "rate limit" in result["error_message"].lower()
