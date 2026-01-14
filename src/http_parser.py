"""
Parser for .http files (REST Client format).
Supports parsing HTTP requests with headers, body, variables, and comments.
"""

import re
from typing import Dict, List, Optional, Tuple
from dataclasses import dataclass


@dataclass
class HttpRequest:
    """Represents a parsed HTTP request."""
    method: str
    url: str
    headers: Dict[str, str]
    body: Optional[str] = None
    name: Optional[str] = None
    variables: Dict[str, str] = None
    
    def __post_init__(self):
        if self.variables is None:
            self.variables = {}


class HttpParser:
    """Parser for .http files."""
    
    def __init__(self, variables: Optional[Dict[str, str]] = None):
        """
        Initialize parser with optional variables.
        
        Args:
            variables: Dictionary of variables to substitute in requests
        """
        self.variables = variables or {}
    
    def parse_file(self, file_path: str) -> List[HttpRequest]:
        """
        Parse a .http file and return a list of HTTP requests.
        
        Args:
            file_path: Path to the .http file
            
        Returns:
            List of HttpRequest objects
        """
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        return self.parse_content(content)
    
    def parse_content(self, content: str) -> List[HttpRequest]:
        """
        Parse HTTP request content.
        
        Args:
            content: String content of .http file
            
        Returns:
            List of HttpRequest objects
        """
        requests = []
        
        # Split by request separators (### or ### with name)
        request_blocks = re.split(r'^###\s*(.*?)$', content, flags=re.MULTILINE)
        
        # First element is content before first ###, rest are alternating name/content
        if len(request_blocks) == 1:
            # No separators, treat entire content as one request
            request = self._parse_single_request(request_blocks[0])
            if request:
                requests.append(request)
        else:
            # Process blocks: skip first (pre-first-###), then pairs of name/content
            for i in range(1, len(request_blocks), 2):
                name = request_blocks[i].strip() if i < len(request_blocks) else None
                request_content = request_blocks[i + 1] if i + 1 < len(request_blocks) else ""
                
                request = self._parse_single_request(request_content, name)
                if request:
                    requests.append(request)
        
        return requests
    
    def _parse_single_request(self, content: str, name: Optional[str] = None) -> Optional[HttpRequest]:
        """
        Parse a single HTTP request from content.
        
        Args:
            content: Content of a single request
            name: Optional name for the request
            
        Returns:
            HttpRequest object or None if invalid
        """
        lines = content.strip().split('\n')
        if not lines:
            return None
        
        # Find the request line (method + URL)
        request_line = None
        request_line_idx = -1
        
        for i, line in enumerate(lines):
            line = line.strip()
            if not line or line.startswith('#'):
                continue
            
            # Check if it's a request line (starts with HTTP method)
            method_match = re.match(r'^(GET|POST|PUT|DELETE|PATCH|HEAD|OPTIONS)\s+(.+)$', line, re.IGNORECASE)
            if method_match:
                request_line = line
                request_line_idx = i
                break
        
        if not request_line:
            return None
        
        # Parse method and URL
        method_match = re.match(r'^(GET|POST|PUT|DELETE|PATCH|HEAD|OPTIONS)\s+(.+)$', request_line, re.IGNORECASE)
        method = method_match.group(1).upper()
        url = method_match.group(2).strip()
        
        # Substitute variables in URL
        url = self._substitute_variables(url)
        
        # Parse headers (lines between request line and blank line/body)
        headers = {}
        header_end_idx = len(lines)
        
        for i in range(request_line_idx + 1, len(lines)):
            line = lines[i].strip()
            
            if not line:
                header_end_idx = i
                break
            
            if line.startswith('#'):
                continue
            
            # Check if it's a header (key: value)
            if ':' in line:
                parts = line.split(':', 1)
                key = parts[0].strip()
                value = parts[1].strip()
                headers[key] = self._substitute_variables(value)
            else:
                # Not a header, might be start of body
                header_end_idx = i
                break
        
        # Parse body (everything after headers)
        body = None
        body_lines = []
        
        for i in range(header_end_idx + 1, len(lines)):
            line = lines[i]
            # Skip comments
            if not line.strip().startswith('#'):
                body_lines.append(line)
        
        if body_lines:
            body = '\n'.join(body_lines).strip()
            body = self._substitute_variables(body)
        
        return HttpRequest(
            method=method,
            url=url,
            headers=headers,
            body=body,
            name=name,
            variables=self.variables.copy()
        )
    
    def _substitute_variables(self, text: str) -> str:
        """
        Substitute variables in text.
        Supports {{variable}} and {{$variable}} syntax.
        
        Args:
            text: Text with potential variables
            
        Returns:
            Text with variables substituted
        """
        if not text:
            return text
        
        # Replace {{variable}} or {{$variable}}
        def replace_var(match):
            var_name = match.group(1).strip()
            # Remove $ prefix if present
            if var_name.startswith('$'):
                var_name = var_name[1:]
            return self.variables.get(var_name, match.group(0))
        
        return re.sub(r'\{\{\s*\$?(\w+)\s*\}\}', replace_var, text)

