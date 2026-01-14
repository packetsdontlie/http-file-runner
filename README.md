# HTTP Runner

A Python tool for executing `.http` files (REST Client format) and testing APIs with smart, detailed output.

## Features

- ✅ Parse and execute `.http` files (REST Client format)
- ✅ Support for all HTTP methods (GET, POST, PUT, DELETE, PATCH, etc.)
- ✅ Variable substitution (`{{variable}}` syntax)
- ✅ Colored, formatted output with statistics
- ✅ Response time tracking
- ✅ Verbose mode for detailed response inspection
- ✅ SSL verification control
- ✅ Configurable timeouts

## Installation

1. Install dependencies:
```bash
cd src
pip install -r requirements.txt
```

2. Make the script executable (optional):
```bash
chmod +x src/http_runner.py
```

## Usage

### Basic Usage

```bash
python src/http_runner.py api-tests.http
```

### With Variables

Create a variables file (`vars.env`):
```
base_url=https://api.example.com
api_key=your-api-key-here
```

Then use it:
```bash
python src/http_runner.py api-tests.http --variables vars.env
```

### Verbose Mode

Show detailed response bodies:
```bash
python src/http_runner.py api-tests.http --verbose
```

### Other Options

```bash
# Custom timeout
python src/http_runner.py api-tests.http --timeout 60

# Disable SSL verification (not recommended for production)
python src/http_runner.py api-tests.http --no-verify-ssl

# Disable colored output
python src/http_runner.py api-tests.http --no-color

# Exit with error code on failure (useful for CI/CD)
python src/http_runner.py api-tests.http --exit-on-failure
```

## .http File Format

The tool supports the REST Client `.http` file format:

```http
### Get all users
GET https://api.example.com/users
Authorization: Bearer {{api_key}}

### Create a new user
POST https://api.example.com/users
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com"
}

### Get user by ID
GET {{base_url}}/users/123
Authorization: Bearer {{api_key}}
```

### Features Supported

- **Request separators**: Use `###` to separate multiple requests
- **Named requests**: `### Request Name` gives a name to the request
- **Headers**: `Header-Name: value` format
- **Body**: Content after headers (blank line separates headers from body)
- **Variables**: `{{variable}}` or `{{$variable}}` syntax
- **Comments**: Lines starting with `#` are ignored

## Output

The tool provides smart, colored output including:

- ✅ **Summary**: Total requests, success/failure counts
- ✅ **Per-request details**: Method, URL, status code, response time
- ✅ **Statistics**: Average, min, max response times
- ✅ **Error details**: Clear error messages for failed requests
- ✅ **Response preview**: In verbose mode, shows response bodies

### Example Output

```
Test Summary
  Total Requests: 3
  ✓ Successful: 2
  ✗ Failed: 1
  Status: FAILED

[1/3] Get all users ✓ 200
  Method: GET
  URL: https://api.example.com/users
  Time: 0.234s
  Status: 200
  Content-Type: application/json

[2/3] Create a new user ✓ 201
  Method: POST
  URL: https://api.example.com/users
  Time: 0.456s
  Status: 201
  Content-Type: application/json

[3/3] Get user by ID ✗ 404
  Method: GET
  URL: https://api.example.com/users/123
  Time: 0.123s
  Status: 404
  Content-Type: application/json

Statistics
  Average Response Time: 0.271s
  Min Response Time: 0.123s
  Max Response Time: 0.456s
  Total Execution Time: 0.813s
```

## Project Structure

```
http-runner/
├── README.md          # This file
└── src/
    ├── http_parser.py      # Parser for .http files
    ├── request_executor.py # HTTP request executor
    ├── output_formatter.py # Smart output formatting
    ├── http_runner.py      # Main CLI entry point
    ├── requirements.txt    # Python dependencies
    └── example.http        # Example .http file
```

## License

MIT

