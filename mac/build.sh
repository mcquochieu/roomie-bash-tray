#!/bin/bash
set -euo pipefail
cd "$(dirname "$0")/.."
app=bin/RMH.app
mkdir -p "$app/Contents/MacOS"
cat > "$app/Contents/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict>
<key>CFBundleExecutable</key><string>RMH</string>
<key>CFBundleName</key><string>RMH</string>
<key>CFBundleIdentifier</key><string>io.github.mcquochieu.rmh</string>
<key>CFBundlePackageType</key><string>APPL</string>
<key>CFBundleVersion</key><string>2</string>
<key>LSUIElement</key><true/>
</dict></plist>
PLIST
for arch in arm64 x86_64; do
  xcrun swiftc -swift-version 5 -O -target "$arch-apple-macos12.0" mac/main.swift -o "bin/RMH-$arch"
done
lipo -create bin/RMH-arm64 bin/RMH-x86_64 -output "$app/Contents/MacOS/RMH"
codesign --force --sign - "$app"
ditto -c -k --keepParent "$app" bin/RMH.zip
