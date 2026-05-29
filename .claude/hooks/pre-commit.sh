#!/bin/bash

echo "🔍 Corriendo typecheck antes del commit..."

# Typecheck React
cd frontend
npm run typecheck
if [ $? -ne 0 ]; then
  echo "❌ TypeScript typecheck falló. Corregí los errores antes de commitear."
  exit 1
fi
cd ..

# Build .NET (valida compilación — filtra warnings de caché MSBuild)
BUILD_OUTPUT=$(dotnet build BikeRental.API --no-restore 2>&1)
BUILD_ERRORS=$(echo "$BUILD_OUTPUT" | grep -c "^.*: error CS")
if [ "$BUILD_ERRORS" -gt 0 ]; then
  echo "$BUILD_OUTPUT"
  echo "❌ .NET build falló. Corregí los errores antes de commitear."
  exit 1
fi

echo "✅ Typecheck OK. Procediendo con el commit."
exit 0
