#!/usr/bin/env bash
# Gera ServirNewYorkCity.prefab + ServirCityPlacement (requer Unity 6000.4.5f1).
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
PROJECT="$ROOT/unity-app/VR"
UNITY="${UNITY_PATH:-/Applications/Unity/Hub/Editor/6000.4.5f1/Unity.app/Contents/MacOS/Unity}"
LOG="$ROOT/unity-servir-bake.log"

if [[ ! -x "$UNITY" ]]; then
  echo "Unity não encontrado: $UNITY" >&2
  exit 1
fi

echo "A bakear Servir NYC em: $PROJECT"
echo "Log: $LOG"

"$UNITY" -batchmode -nographics \
  -projectPath "$PROJECT" \
  -executeMethod ServirCitySetupEditor.BatchSetupServirCityAndQuit \
  -logFile "$LOG"

echo "Concluído. Verifique:"
echo "  $PROJECT/Assets/Resources/ServirNewYorkCity.prefab"
echo "  $PROJECT/Assets/AppData/ServirCityPlacement.asset"
