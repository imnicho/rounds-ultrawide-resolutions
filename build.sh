#!/bin/bash
set -e

STUBS_DIR="stubs"
LIB_DIR="lib"
BEPINEX_DIR="packages/bepinex/BepInEx/core"
OUT="UltrawideResolutions.dll"
NETSTANDARD=$(find /Library/Frameworks/Mono.framework -name "netstandard.dll" -path "*/4.7*" 2>/dev/null | head -1)

if [ -z "$NETSTANDARD" ]; then
    echo "Error: netstandard.dll not found. Install Mono framework."
    exit 1
fi

echo "Building Unity stubs..."
mcs -target:library -out:$STUBS_DIR/UnityEngine.CoreModule.dll $STUBS_DIR/UnityEngine.CoreModule.cs -nowarn:0649,0169,0414
mcs -target:library -out:$STUBS_DIR/UnityEngine.dll $STUBS_DIR/UnityEngineForwarder.cs -r:$STUBS_DIR/UnityEngine.CoreModule.dll -nowarn:0649
mcs -target:library -out:$STUBS_DIR/UnityEngine.UIModule.dll $STUBS_DIR/UnityEngine.UIModule.cs -r:$STUBS_DIR/UnityEngine.CoreModule.dll -nowarn:0649
mcs -target:library -out:$STUBS_DIR/UnityEngine.UI.dll $STUBS_DIR/UnityEngine.UI.cs -r:$STUBS_DIR/UnityEngine.CoreModule.dll -nowarn:0649
mcs -target:library -out:$STUBS_DIR/Unity.TextMeshPro.dll $STUBS_DIR/Unity.TextMeshPro.cs -r:$STUBS_DIR/UnityEngine.CoreModule.dll -nowarn:0649

echo "Building $OUT..."
mcs -target:library -out:$OUT \
  src/Plugin.cs \
  src/ResolutionConfig.cs \
  src/ResolutionManager.cs \
  src/ResolutionGui.cs \
  src/Patches/ResolutionPatches.cs \
  -r:$BEPINEX_DIR/BepInEx.dll \
  -r:$BEPINEX_DIR/0Harmony.dll \
  -r:$STUBS_DIR/UnityEngine.dll \
  -r:$STUBS_DIR/UnityEngine.CoreModule.dll \
  -r:$STUBS_DIR/UnityEngine.UIModule.dll \
  -r:$STUBS_DIR/UnityEngine.UI.dll \
  -r:$STUBS_DIR/Unity.TextMeshPro.dll \
  -r:$LIB_DIR/Assembly-CSharp.dll \
  -r:$NETSTANDARD \
  -nowarn:0649,0169

echo "Build complete: $OUT ($(wc -c < $OUT | tr -d ' ') bytes)"
