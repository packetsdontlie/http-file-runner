# HTTP Runner - C# Port

A C# port of the HTTP Runner tool for executing `.http` files (REST Client format) and testing APIs with smart, detailed output.

## Features

- ✅ Parse and execute `.http` files (REST Client format)
- ✅ Support for all HTTP methods (GET, POST, PUT, DELETE, PATCH, etc.)
- ✅ Variable substitution (`{{variable}}` syntax)
- ✅ Colored, formatted output with statistics
- ✅ Response time tracking
- ✅ Verbose mode for detailed response inspection
- ✅ SSL verification control
- ✅ Configurable timeouts
- ✅ Async/await support for high performance

## Requirements

- .NET 10.0 SDK or later
- Windows, macOS, or Linux

## Installation

1. Install .NET 10.0 SDK from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download)

2. Restore dependencies:
```bash
cd ports/c-sharp
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

## Usage

### Basic Usage

```bash
dotnet run -- example.http
```

Or build and run:
```bash
dotnet build -c Release
./bin/Release/net10.0/HttpRunner example.http
```

### With Variables

Create a variables file (`vars.env`):
```
base_url=https://api.example.com
api_key=your-api-key-here
```

Then use it:
```bash
dotnet run -- example.http --variables vars.env
```

### Verbose Mode

Show detailed response bodies:
```bash
dotnet run -- example.http --verbose
```

### Other Options

```bash
# Custom timeout
dotnet run -- example.http --timeout 60

# Disable SSL verification (not recommended for production)
dotnet run -- example.http --no-verify-ssl

# Disable colored output
dotnet run -- example.http --no-color

# Exit with error code on failure (useful for CI/CD)
dotnet run -- example.http --exit-on-failure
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
ports/c-sharp/
├── HttpRequest.cs          # HTTP request data model
├── HttpParser.cs            # Parser for .http files
├── RequestResult.cs         # Request execution result
├── RequestExecutor.cs       # HTTP request executor
├── OutputFormatter.cs       # Smart output formatting
├── Program.cs               # Main CLI entry point
├── HttpRunner.csproj        # Project file
├── HttpRunner.Tests.csproj  # Test project file
├── HttpParserTests.cs       # Unit tests
├── example.http             # Example .http file
└── README.md                # This file
```

## Running Tests

```bash
dotnet test
```

## Building for Release

```bash
dotnet build -c Release
```

The executable will be in `bin/Release/net10.0/HttpRunner` (or `HttpRunner.exe` on Windows).

## Differences from Python Version

- Uses async/await for better performance
- Uses `HttpClient` instead of `requests` library
- Uses `System.CommandLine` for CLI argument parsing
- Uses `System.Text.Json` for JSON formatting
- Requires .NET 8.0 runtime

## License

MIT

