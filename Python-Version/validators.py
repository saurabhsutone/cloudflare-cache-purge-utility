import re
from urllib.parse import urlparse

_DOMAIN_RE = re.compile(
    r"^(?=.{1,253}$)(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+"
    r"[A-Za-z]{2,63}$"
)


def is_valid_domain(domain: str) -> bool:
    if not domain or not isinstance(domain, str):
        return False
    domain = domain.strip().rstrip(".")
    if "://" in domain or not _DOMAIN_RE.fullmatch(domain):
        return False
    return True


def is_valid_zone_id(zone_id: str) -> bool:
    if not zone_id or not isinstance(zone_id, str):
        return False
    return bool(re.fullmatch(r"[0-9a-fA-F]{32}", zone_id.strip()))


def is_valid_api_token(token: str) -> bool:
    if not token or not isinstance(token, str):
        return False
    token = token.strip()
    return len(token) >= 20 and not any(ch.isspace() for ch in token)


def is_valid_url(url: str) -> bool:
    if not url or not isinstance(url, str):
        return False
    url = url.strip()
    if len(url) > 2048:
        return False
    try:
        parsed = urlparse(url)
        return (
            parsed.scheme in {"http", "https"}
            and bool(parsed.netloc)
            and " " not in url
            and not parsed.username
            and not parsed.password
        )
    except ValueError:
        return False
