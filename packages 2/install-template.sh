#!/bin/bash
set -e

echo "=========================================="
echo "  PhroneIQ Clean Architecture Template"
echo "  Installation Script"
echo "=========================================="
echo ""

# Get the script directory
SCRIPT_DIR="$( cd "$( dirname "${BASH_SOURCE[0]}" )" && pwd )"
PACKAGE_FILE="$SCRIPT_DIR/PhroneIQ.CleanArchitecture.Template.1.0.0.nupkg"

# Check if package exists
if [ ! -f "$PACKAGE_FILE" ]; then
    echo "❌ Error: Template package not found!"
    echo "Expected: $PACKAGE_FILE"
    exit 1
fi

echo "Installing template from:"
echo "  $PACKAGE_FILE"
echo ""

# Install the template
dotnet new install "$PACKAGE_FILE"

if [ $? -eq 0 ]; then
    echo ""
    echo "=========================================="
    echo "✅ Installation Successful!"
    echo "=========================================="
    echo ""
    echo "Template installed: ruby-clean-template"
    echo ""
    echo "Create a new project:"
    echo "  dotnet new ruby-clean-template -n MyMicroservice"
    echo ""
    echo "With custom options:"
    echo "  dotnet new ruby-clean-template -n MyService \\"
    echo "    --company-name Acme \\"
    echo "    --database SqlServer"
    echo ""
    echo "View all options:"
    echo "  dotnet new ruby-clean-template -h"
    echo ""
    echo "For full documentation, see README.md"
    echo ""
else
    echo ""
    echo "❌ Installation failed!"
    echo "Please check the error messages above."
    exit 1
fi
