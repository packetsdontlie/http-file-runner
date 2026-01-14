#!/bin/bash
# Test script for C# HTTP Runner

set -e

echo "Building HTTP Runner..."
dotnet build

echo ""
echo "Running tests..."
dotnet test

echo ""
echo "Testing with example.http..."
dotnet run -- example.http

echo ""
echo "All tests passed!"

