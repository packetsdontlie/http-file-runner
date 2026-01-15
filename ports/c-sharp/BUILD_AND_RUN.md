# Building and Running HTTP Runner (C#)

## Quick Start

1. **Restore packages:**
   ```bash
   cd ports/c-sharp
   dotnet restore HttpRunner.sln
   ```

2. **Build the solution:**
   ```bash
   dotnet build HttpRunner.sln
   ```

3. **Run with the example file:**
   ```bash
   # Option 1: Using dotnet run
   dotnet run --project HttpRunner.csproj -- example.http
   
   # Option 2: Using the run script
   ./run.sh example.http
   
   # Option 3: Build and run the executable directly
   dotnet build HttpRunner.csproj -c Release
   ./bin/Release/net10.0/HttpRunner example.http
   ```

## Common Issues

### "Multiple projects found" error
If you get an error about multiple projects, specify the project explicitly:
```bash
dotnet run --project HttpRunner.csproj -- example.http
```

### "File not found" error
Make sure you're running from the `ports/c-sharp` directory, or use the full path:
```bash
dotnet run --project HttpRunner.csproj -- /full/path/to/example.http
```

### Package restore issues
If packages fail to restore, try:
```bash
dotnet clean HttpRunner.sln
dotnet restore HttpRunner.sln
dotnet build HttpRunner.sln
```

## Running Tests

```bash
dotnet test HttpRunner.sln
```

## Command Line Options

```bash
# Basic usage
dotnet run --project HttpRunner.csproj -- example.http

# With verbose output
dotnet run --project HttpRunner.csproj -- example.http --verbose

# With variables file
dotnet run --project HttpRunner.csproj -- example.http --variables vars.env

# With custom timeout
dotnet run --project HttpRunner.csproj -- example.http --timeout 60

# Disable SSL verification (not recommended for production)
dotnet run --project HttpRunner.csproj -- example.http --no-verify-ssl

# Disable colored output
dotnet run --project HttpRunner.csproj -- example.http --no-color

# Exit with error code on failure (useful for CI/CD)
dotnet run --project HttpRunner.csproj -- example.http --exit-on-failure
```

