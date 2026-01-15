#!/bin/bash
# Run script for C# HTTP Runner

set -e

# Get the directory where this script is located
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
cd "$SCRIPT_DIR"

# Build the project
echo "Building HTTP Runner..."
dotnet build HttpRunner.csproj --no-restore 2>&1 || dotnet build HttpRunner.csproj

# Run with example.http if no arguments provided
if [ $# -eq 0 ]; then
    echo ""
    echo "Running with example.http..."
    dotnet run --project HttpRunner.csproj -- example.http
else
    echo ""
    echo "Running with provided arguments..."
    dotnet run --project HttpRunner.csproj -- "$@"
fi

