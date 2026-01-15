#!/usr/bin/env python3
"""
HTTP Runner - Execute .http files and test APIs.
Main CLI entry point.
"""

import argparse
import sys
import os
from pathlib import Path
from typing import Dict, Optional

from .http_parser import HttpParser, HttpRequest
from .request_executor import RequestExecutor
from .output_formatter import OutputFormatter


def load_variables(var_file: Optional[str]) -> Dict[str, str]:
    """
    Load variables from a file.
    Expected format: KEY=VALUE (one per line)
    
    Args:
        var_file: Path to variables file
        
    Returns:
        Dictionary of variables
    """
    variables = {}
    
    if var_file and os.path.exists(var_file):
        with open(var_file, 'r') as f:
            for line in f:
                line = line.strip()
                if line and not line.startswith('#') and '=' in line:
                    key, value = line.split('=', 1)
                    variables[key.strip()] = value.strip()
    
    return variables


def main():
    """Main CLI entry point."""
    parser = argparse.ArgumentParser(
        description='Execute .http files and test APIs',
        formatter_class=argparse.RawDescriptionHelpFormatter,
        epilog="""
Examples:
  %(prog)s api-tests.http
  %(prog)s api-tests.http --verbose
  %(prog)s api-tests.http --variables vars.env
  %(prog)s api-tests.http --timeout 60 --no-verify-ssl
        """
    )
    
    parser.add_argument(
        'http_file',
        type=str,
        help='Path to .http file to execute'
    )
    
    parser.add_argument(
        '-v', '--verbose',
        action='store_true',
        help='Show verbose output including response bodies'
    )
    
    parser.add_argument(
        '--variables',
        type=str,
        metavar='FILE',
        help='Path to variables file (KEY=VALUE format)'
    )
    
    parser.add_argument(
        '--timeout',
        type=int,
        default=30,
        metavar='SECONDS',
        help='Request timeout in seconds (default: 30)'
    )
    
    parser.add_argument(
        '--no-verify-ssl',
        action='store_true',
        help='Disable SSL certificate verification'
    )
    
    parser.add_argument(
        '--no-color',
        action='store_true',
        help='Disable colored output'
    )
    
    parser.add_argument(
        '--exit-on-failure',
        action='store_true',
        help='Exit with non-zero code if any request fails'
    )
    
    args = parser.parse_args()
    
    # Check if file exists
    if not os.path.exists(args.http_file):
        print(f"Error: File not found: {args.http_file}", file=sys.stderr)
        sys.exit(1)
    
    # Load variables
    variables = load_variables(args.variables)
    
    # Initialize components
    http_parser = HttpParser(variables=variables)
    executor = RequestExecutor(timeout=args.timeout, verify_ssl=not args.no_verify_ssl)
    formatter = OutputFormatter(color=not args.no_color, verbose=args.verbose)
    
    try:
        # Parse HTTP file
        try:
            requests = http_parser.parse_file(args.http_file)
        except Exception as e:
            print(f"Error parsing .http file: {e}", file=sys.stderr)
            sys.exit(1)
        
        if not requests:
            print("No HTTP requests found in file.", file=sys.stderr)
            sys.exit(1)
        
        # Execute requests
        results = []
        for request in requests:
            result = executor.execute(request)
            results.append(result)
        
        # Format and display results
        output = formatter.format_results(results)
        print(output)
        
        # Exit with appropriate code
        if args.exit_on_failure:
            failed = any(not r.success for r in results)
            if failed:
                sys.exit(1)
        
    except KeyboardInterrupt:
        print("\n\nInterrupted by user.", file=sys.stderr)
        sys.exit(130)
    except Exception as e:
        print(f"Unexpected error: {e}", file=sys.stderr)
        sys.exit(1)
    finally:
        executor.close()


if __name__ == '__main__':
    main()

