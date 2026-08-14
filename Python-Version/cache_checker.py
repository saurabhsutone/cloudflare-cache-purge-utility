import requests
from typing import Dict, Any, Tuple

TIMEOUT_SECONDS = 10

def check_cache_status(url: str) -> Tuple[bool, Dict[str, Any]]:
    """
    Checks the HTTP cache status of a URL.
    Returns (success_boolean, status_dict)
    """
    result = {
        "http_status": None,
        "headers": {},
        "error_message": None
    }
    
    try:
        session = requests.Session()
        session.headers.update({"User-Agent": "Cloudflare-Cache-Purge/1.0.0"})
        
        # Prefer HEAD request
        response = session.head(url, timeout=TIMEOUT_SECONDS, allow_redirects=True)
        
        # If HEAD fails or gives weird result (some servers block HEAD), fallback to GET
        if response.status_code == 405 or "CF-Cache-Status" not in response.headers:
            response = session.get(url, timeout=TIMEOUT_SECONDS, allow_redirects=True)
            
        result["http_status"] = response.status_code
        
        # Extract desired headers
        desired_headers = ["CF-Cache-Status", "Age", "CF-Ray", "Cache-Control", "Content-Type"]
        
        for h in desired_headers:
            if h in response.headers:
                result["headers"][h] = response.headers[h]
            # Case-insensitive check as well just in case
            elif h.lower() in response.headers:
                 result["headers"][h] = response.headers[h.lower()]
                 
        return True, result
        
    except requests.exceptions.Timeout:
        result["error_message"] = "Request timed out"
        return False, result
    except requests.exceptions.ConnectionError:
        result["error_message"] = "Connection/DNS failure"
        return False, result
    except Exception:
        result["error_message"] = "An unexpected error occurred while checking cache"
        return False, result
