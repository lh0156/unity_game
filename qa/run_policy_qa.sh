#!/usr/bin/env bash
set -euo pipefail

PROJECT_ROOT="/Users/developseop/Desktop/life/unity-pop-rush-prototype"
UNITY_BIN="/Applications/Unity/Hub/Editor/2022.3.62f3/Unity.app/Contents/MacOS/Unity"
STAMP="$(date +%Y%m%d_%H%M%S)"
REPEAT_COUNT="${REPEAT_COUNT:-3}"

if [[ ! -x "$UNITY_BIN" ]]; then
  echo "[FAIL] Unity binary not found: $UNITY_BIN"
  exit 1
fi

for (( i=1; i<=REPEAT_COUNT; i++ )); do
  RUN_TAG="${STAMP}_r${i}"
  CLONE="/tmp/PopRushPolicyQA_${RUN_TAG}"
  COMPILE_LOG="/tmp/poprush_policy_compile_${RUN_TAG}.log"
  QACLI_LOG="/tmp/poprush_policy_qacli_${RUN_TAG}.log"

  mkdir -p "$CLONE"
  rsync -a --delete --exclude Library --exclude Temp --exclude Logs --exclude Obj --exclude .git "$PROJECT_ROOT/" "$CLONE/"

  "$UNITY_BIN" -batchmode -nographics -projectPath "$CLONE" -quit -logFile "$COMPILE_LOG"
  "$UNITY_BIN" -batchmode -nographics -projectPath "$CLONE" -executeMethod PopRushQaCli.Run -quit -logFile "$QACLI_LOG"

  echo "RUN=$i/$REPEAT_COUNT PROJECT_CLONE=$CLONE"
  echo "RUN=$i/$REPEAT_COUNT COMPILE_LOG=$COMPILE_LOG"
  echo "RUN=$i/$REPEAT_COUNT QACLI_LOG=$QACLI_LOG"

  if rg -n "error CS|Scripts have compiler errors|PopRush QA FAILED|Aborting batchmode" "$COMPILE_LOG" "$QACLI_LOG" >/dev/null 2>&1; then
    echo "[FAIL] Policy QA detected failures on run $i."
    rg -n "error CS|Scripts have compiler errors|PopRush QA FAILED|Aborting batchmode" "$COMPILE_LOG" "$QACLI_LOG" || true
    exit 1
  fi

  if ! rg -n "PopRush QA PASS" "$QACLI_LOG" >/dev/null 2>&1; then
    echo "[FAIL] QA PASS marker missing on run $i."
    exit 1
  fi
done

echo "[PASS] Policy QA passed (${REPEAT_COUNT} consecutive runs)."
