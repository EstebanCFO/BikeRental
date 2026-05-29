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

# Build .NET (valida compilación)
dotnet build BikeRental.API --no-restore -q
if [ $? -ne 0 ]; then
  echo "❌ .NET build falló. Corregí los errores antes de commitear."
  exit 1
fi

echo "✅ Typecheck OK. Procediendo con el commit."
exit 0
