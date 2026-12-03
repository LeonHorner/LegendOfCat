#!/usr/bin/env bash
# Run inside a fresh Xvfb display. Exercise the packaged desktop path in isolation.
set -euo pipefail
image=$(realpath "$1")
mode=$2
profile=$(mktemp -d)
export XDG_CONFIG_HOME="$profile/config" XDG_DATA_HOME="$profile/data"
mkdir -p "$XDG_CONFIG_HOME" "$XDG_DATA_HOME"
openbox >"$profile/openbox.log" 2>&1 &
xcompmgr >"$profile/compositor.log" 2>&1 &
for ((i=0; i<100; i++)); do
    xprop -root _NET_SUPPORTING_WM_CHECK | grep -q 'window id' && break
    sleep 0.1
done
xmessage -name FocusProbe -title FocusProbe 'Independent test window' >"$profile/probe.log" 2>&1 &
probe=$(timeout 15 xdotool search --sync --onlyvisible --name '^FocusProbe$' | head -1)
timeout 15 xdotool windowactivate --sync "$probe"
setsid env -u CI LEGENDOFCAT_STARTUP_TRACE=1 "$image" >"$profile/player.log" 2>&1 &
app=$!
trap 'kill -TERM -- "-$app" 2>/dev/null || true' EXIT
timeout 30 xdotool search --sync --onlyvisible --name '^Legend of Cat$' >/dev/null
expected=LegendOfCat
if [[ $mode == away ]]; then
    expected=FocusProbe
    timeout 10 xdotool windowactivate --sync "$probe"
fi
log="$XDG_DATA_HOME/LeonHorner/LegendOfCat/startup.log"
for ((i=0; i<900; i++)); do
    grep -qs 'Splash closed' "$log" && break
    kill -0 "$app" 2>/dev/null || break
    sleep 0.1
done
tail -15 "$profile/player.log"
cat "$log"
grep -q 'menu ready: True, window covered: True' "$log"
grep -q 'Splash closed' "$log"
active=$(xdotool getactivewindow getwindowname)
echo "Foreground after $mode handoff: $active (expected $expected)"
[[ $active == "$expected" ]]
