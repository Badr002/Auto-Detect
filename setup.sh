#!/bin/bash

# Setup script for Auto-Detect Workspace

echo "==================================="
echo "Auto-Detect Setup Script"
echo "==================================="
echo ""

# Check for .NET SDK
echo "Checking .NET SDK installation..."
if ! command -v dotnet &> /dev/null
then
    echo "ERROR: .NET SDK is not installed. Please install .NET 8.0 SDK"
    exit 1
fi

echo "✓ .NET SDK found: $(dotnet --version)"
echo ""

# Check for Node.js
echo "Checking Node.js installation..."
if ! command -v node &> /dev/null
then
    echo "ERROR: Node.js is not installed. Please install Node.js 18+"
    exit 1
fi

echo "✓ Node.js found: $(node --version)"
echo "✓ npm found: $(npm --version)"
echo ""

# Restore NuGet packages
echo "Restoring NuGet packages..."
cd Backend
dotnet restore Backend.sln
cd ..

# Install Angular dependencies
echo ""
echo "Installing Angular dependencies..."
cd Frontend/AngularDashboard
npm install
cd ../..

echo ""
echo "==================================="
echo "Setup completed successfully!"
echo "==================================="
echo ""
echo "To start development:"
echo "  Backend: cd Backend && dotnet run --project ApiGateway"
echo "  Frontend: cd Frontend/AngularDashboard && npm start"
