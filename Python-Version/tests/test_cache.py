from unittest.mock import MagicMock
from cache_checker import check_cache_status


def test_check_cache_status_success_head(monkeypatch):
    mock_response = MagicMock()
    mock_response.status_code = 200
    mock_response.headers = {
        "CF-Cache-Status": "HIT",
        "Age": "123",
        "Content-Type": "text/html",
    }

    session_mock = MagicMock()
    session_mock.head.return_value = mock_response
    monkeypatch.setattr("requests.Session", lambda: session_mock)

    success, result = check_cache_status("https://example.com")

    assert success is True
    assert result["http_status"] == 200
    assert result["headers"]["CF-Cache-Status"] == "HIT"
    assert result["headers"]["Age"] == "123"
    assert result["headers"]["Content-Type"] == "text/html"
    session_mock.get.assert_not_called()


def test_check_cache_status_fallback_get(monkeypatch):
    mock_head = MagicMock()
    mock_head.status_code = 405
    mock_head.headers = {}

    mock_get = MagicMock()
    mock_get.status_code = 200
    mock_get.headers = {"CF-Cache-Status": "MISS"}

    session_mock = MagicMock()
    session_mock.head.return_value = mock_head
    session_mock.get.return_value = mock_get
    monkeypatch.setattr("requests.Session", lambda: session_mock)

    success, result = check_cache_status("https://example.com")

    assert success is True
    assert result["http_status"] == 200
    assert result["headers"]["CF-Cache-Status"] == "MISS"
    session_mock.head.assert_called_once()
    session_mock.get.assert_called_once()
