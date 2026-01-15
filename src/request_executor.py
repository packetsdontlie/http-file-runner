"""
HTTP request executor using the requests library.
Executes HttpRequest objects and returns detailed results.
"""

import requests
import time
from typing import Dict, Optional, Any
from dataclasses import dataclass, field
from .http_parser import HttpRequest


@dataclass
class RequestResult:
    """Result of executing an HTTP request."""
    request: HttpRequest
    status_code: Optional[int] = None
    response_headers: Dict[str, str] = field(default_factory=dict)
    response_body: Optional[str] = None
    response_time: float = 0.0
    success: bool = False
    error: Optional[str] = None
    content_type: Optional[str] = None
    
    def __post_init__(self):
        if self.content_type is None and self.response_headers:
            self.content_type = self.response_headers.get('Content-Type', '')


class RequestExecutor:
    """Executes HTTP requests and returns detailed results."""
    
    def __init__(self, timeout: int = 30, verify_ssl: bool = True):
        """
        Initialize executor.
        
        Args:
            timeout: Request timeout in seconds
            verify_ssl: Whether to verify SSL certificates
        """
        self.timeout = timeout
        self.verify_ssl = verify_ssl
        self.session = requests.Session()
    
    def execute(self, http_request: HttpRequest) -> RequestResult:
        """
        Execute an HTTP request.
        
        Args:
            http_request: HttpRequest object to execute
            
        Returns:
            RequestResult with execution details
        """
        result = RequestResult(request=http_request)
        
        try:
            # Prepare request
            method = http_request.method.lower()
            url = http_request.url
            headers = http_request.headers
            data = http_request.body
            
            # Start timing
            start_time = time.time()
            
            # Execute request
            response = self.session.request(
                method=method,
                url=url,
                headers=headers,
                data=data,
                timeout=self.timeout,
                verify=self.verify_ssl,
                allow_redirects=True
            )
            
            # Calculate response time
            result.response_time = time.time() - start_time
            
            # Extract response details
            result.status_code = response.status_code
            result.response_headers = dict(response.headers)
            result.content_type = response.headers.get('Content-Type', '')
            
            # Try to decode response body
            try:
                # Try to get text representation
                result.response_body = response.text
            except Exception:
                # If text decoding fails, use content
                result.response_body = str(response.content)
            
            # Determine success (2xx status codes)
            result.success = 200 <= response.status_code < 300
            
        except requests.exceptions.Timeout:
            result.error = f"Request timed out after {self.timeout} seconds"
        except requests.exceptions.ConnectionError as e:
            result.error = f"Connection error: {str(e)}"
        except requests.exceptions.RequestException as e:
            result.error = f"Request error: {str(e)}"
        except Exception as e:
            result.error = f"Unexpected error: {str(e)}"
        
        return result
    
    def close(self):
        """Close the session."""
        self.session.close()

