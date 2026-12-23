#!/usr/bin/env bash
# Run from the Unity project root, after "Build Scene" and "Build WebGL".
# Usage: bash upload.sh https://github.com/<user>/<repo>.git
set -euo pipefail

[ $# -eq 1 ] || { echo "Usage: bash upload.sh <repo-url>"; exit 1; }
[ ! -e .git ] || { echo "A .git folder already exists here. Stopping."; exit 1; }
for f in ProjectSettings Packages Assets/Scenes/Main.unity Build/WebGL/index.html; do
  [ -e "$f" ] || { echo "Missing: $f"; exit 1; }
done

commit() {
  msg=$1; shift
  git add -- "$@"
  git diff --cached --quiet || git commit -qm "$msg"
}

git init -q
git symbolic-ref HEAD refs/heads/main
commit "Set up Unity project settings" .gitignore ProjectSettings Packages
commit "Add slot machine art" Assets/UI
commit "Add sound effects" Assets/Sounds
commit "Add core game logic" Assets/Scripts/Core
commit "Add UI view and audio hooks" Assets/Scripts/UI Assets/Scripts/Audio
commit "Add editor scene builder" Assets/Editor
commit "Add scene and prefabs" Assets/Scenes Assets/Prefabs
commit "Add WebGL build" Build/WebGL
commit "Add README" README.md
commit "Add remaining project files" .

git remote add origin "$1"
git push -u origin main
