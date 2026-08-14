import requests
from typing import Dict, Any, Tuple

CLOUDFLARE_API_URL = "https://api.cloudflare.com/client/v4"
TIMEOUT_SECONDS = 15

def purge_cache(zone_id: str, api_token: str, url: str) -> Tuple[bool, Dict[str, Any]]:
    """
    Purge a specific URL from Cloudflare cache.
    Returns (success_boolean, result_data_dict)
    """
    endpoint = f"{CLOUDFLARE_API_URL}/zones/{zone_id}/purge_cache"
    
    headers = {
        "Authorization": f"Bearer {api_token}",
        "Content-Type": "application/json"
    }
    
    payload = {
        "files": [url]
    }
    
    result = {
        "http_status": None,
        "success": False,
        "request_id": None,
        "error_code": None,
        "error_message": None,
        "retry_after": None,
        "raw_error": None
    }
    
    try:
        # Create session and explicitly set User-Agent as required
        session = requests.Session()
        session.headers.update({"User-Agent": "Cloudflare-Cache-Purge/1.0.0"})
        
        # We explicitly rely on Requests' default verify=True for TLS validation
        response = session.post(
            endpoint,
            json=payload,
            headers=headers,
            timeout=TIMEOUT_SECONDS
        )
        
        result["http_status"] = response.status_code
        
        if response.status_code == 429:
            result["retry_after"] = response.headers.get("Retry-After")
            result["error_message"] = "Cloudflare API rate limit reached."
            return False, result
            
        try:
            data = response.json()
        except Exception:
            result["error_message"] = "Malformed JSON response from Cloudflare"
            return False, result
            
        if response.status_code in [200, 201] and data.get("success"):
            result["success"] = True
            result["request_id"] = data.get("result", {}).get("id") or "N/A"
            return True, result
        else:
            errors = data.get("errors", [])
            if errors and isinstance(errors, list) and len(errors) > 0:
                first_error = errors[0]
                result["error_code"] = first_error.get("code")
                result["error_message"] = first_error.get("message")
            else:
                result["error_message"] = "Unknown error occurred"
            
            return False, result
            
    except requests.exceptions.Timeout:
        result["error_message"] = "Request timed out"
        return False, result
    except requests.exceptions.ConnectionError:
        result["error_message"] = "Connection/DNS failure"
        return False, result
    except requests.exceptions.RequestException as e:
        # Avoid logging token by not logging the exception object directly
        # RequestException could sometimes stringify the request object containing headers
        result["error_message"] = "An error occurred during the HTTP request"
        return False, result
    except Exception:
        result["error_message"] = "An unexpected error occurred"
        return False, result
