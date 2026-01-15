"""
Smart output formatter for HTTP test results.
Provides colored, formatted output with statistics and details.
"""

import json
from typing import List, Optional
from datetime import datetime
from .request_executor import RequestResult


class OutputFormatter:
    """Formats and displays HTTP test results."""
    
    # ANSI color codes
    GREEN = '\033[92m'
    RED = '\033[91m'
    YELLOW = '\033[93m'
    BLUE = '\033[94m'
    CYAN = '\033[96m'
    MAGENTA = '\033[95m'
    RESET = '\033[0m'
    BOLD = '\033[1m'
    
    def __init__(self, color: bool = True, verbose: bool = False):
        """
        Initialize formatter.
        
        Args:
            color: Whether to use colored output
            verbose: Whether to show verbose details
        """
        self.color = color
        self.verbose = verbose
    
    def _colorize(self, text: str, color: str) -> str:
        """Apply color to text if coloring is enabled."""
        if self.color:
            return f"{color}{text}{self.RESET}"
        return text
    
    def format_results(self, results: List[RequestResult]) -> str:
        """
        Format a list of request results.
        
        Args:
            results: List of RequestResult objects
            
        Returns:
            Formatted string output
        """
        output = []
        
        # Summary header
        output.append(self._format_summary(results))
        output.append("")
        
        # Individual request results
        for i, result in enumerate(results, 1):
            output.append(self._format_single_result(result, i, len(results)))
            output.append("")
        
        # Overall statistics
        output.append(self._format_statistics(results))
        
        return "\n".join(output)
    
    def _format_summary(self, results: List[RequestResult]) -> str:
        """Format summary header."""
        total = len(results)
        successful = sum(1 for r in results if r.success)
        failed = total - successful
        
        status_color = self.GREEN if failed == 0 else self.RED
        status_text = "PASSED" if failed == 0 else "FAILED"
        
        summary = f"{self.BOLD}Test Summary{self.RESET}\n"
        summary += f"  Total Requests: {total}\n"
        summary += f"  {self._colorize('✓ Successful', self.GREEN)}: {successful}\n"
        summary += f"  {self._colorize('✗ Failed', self.RED)}: {failed}\n"
        summary += f"  Status: {self._colorize(status_text, status_color)}"
        
        return summary
    
    def _format_single_result(self, result: RequestResult, index: int, total: int) -> str:
        """Format a single request result."""
        lines = []
        
        # Request header
        request_name = result.request.name or f"Request {index}"
        status_icon = "✓" if result.success else "✗"
        status_color = self.GREEN if result.success else self.RED
        
        header = f"{self.BOLD}[{index}/{total}] {request_name}{self.RESET}"
        if result.error:
            header += f" {self._colorize(status_icon + ' ERROR', self.RED)}"
        elif result.status_code:
            header += f" {self._colorize(status_icon + ' ' + str(result.status_code), status_color)}"
        
        lines.append(header)
        
        # Request details
        lines.append(f"  {self._colorize('Method:', self.CYAN)} {result.request.method}")
        lines.append(f"  {self._colorize('URL:', self.CYAN)} {result.request.url}")
        
        if result.response_time:
            time_color = self.GREEN if result.response_time < 1.0 else self.YELLOW if result.response_time < 3.0 else self.RED
            lines.append(f"  {self._colorize('Time:', self.CYAN)} {self._colorize(f'{result.response_time:.3f}s', time_color)}")
        
        # Error details
        if result.error:
            lines.append(f"  {self._colorize('Error:', self.RED)} {result.error}")
        
        # Response details
        if result.status_code:
            status_color = self._get_status_color(result.status_code)
            lines.append(f"  {self._colorize('Status:', self.CYAN)} {self._colorize(str(result.status_code), status_color)}")
        
        if result.content_type:
            lines.append(f"  {self._colorize('Content-Type:', self.CYAN)} {result.content_type}")
        
        # Response body preview
        if result.response_body and self.verbose:
            body_preview = self._format_response_body(result.response_body, result.content_type)
            if body_preview:
                lines.append(f"  {self._colorize('Response:', self.CYAN)}")
                for line in body_preview.split('\n'):
                    lines.append(f"    {line}")
        
        return "\n".join(lines)
    
    def _format_response_body(self, body: str, content_type: Optional[str] = None) -> str:
        """Format response body for display."""
        if not body:
            return ""
        
        # Limit body length
        max_length = 500
        if len(body) > max_length:
            body = body[:max_length] + "... (truncated)"
        
        # Try to pretty-print JSON
        if content_type and 'json' in content_type.lower():
            try:
                json_obj = json.loads(body)
                return json.dumps(json_obj, indent=2)
            except (json.JSONDecodeError, ValueError):
                pass
        
        return body
    
    def _get_status_color(self, status_code: int) -> str:
        """Get color for HTTP status code."""
        if 200 <= status_code < 300:
            return self.GREEN
        elif 300 <= status_code < 400:
            return self.YELLOW
        elif 400 <= status_code < 500:
            return self.RED
        elif 500 <= status_code < 600:
            return self.RED
        else:
            return self.RESET
    
    def _format_statistics(self, results: List[RequestResult]) -> str:
        """Format overall statistics."""
        if not results:
            return ""
        
        successful_results = [r for r in results if r.success and r.response_time]
        
        lines = [f"{self.BOLD}Statistics{self.RESET}"]
        
        if successful_results:
            response_times = [r.response_time for r in successful_results]
            avg_time = sum(response_times) / len(response_times)
            min_time = min(response_times)
            max_time = max(response_times)
            
            lines.append(f"  Average Response Time: {avg_time:.3f}s")
            lines.append(f"  Min Response Time: {min_time:.3f}s")
            lines.append(f"  Max Response Time: {max_time:.3f}s")
        
        total_time = sum(r.response_time for r in results if r.response_time)
        lines.append(f"  Total Execution Time: {total_time:.3f}s")
        
        return "\n".join(lines)

