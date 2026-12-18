#!/usr/bin/env bash
# Run inside a fresh Xvfb display. Exercise the packaged desktop path in isolation.
set -euo pipefail
image=$(realpath "$1")
mode=$2
profile=$(mktemp -d)
export XDG_CONFIG_HOME="$profile/config" XDG_DATA_HOME="$profile/data"
mkdir -p "$XDG_CONFIG_HOME" "$XDG_DATA_HOME"
app=
cleanup() {
    [[ -n $app ]] && kill -TERM -- "-$app" 2>/dev/null || true
    [[ -n ${probe_pid:-} ]] && kill "$probe_pid" 2>/dev/null || true
}
trap cleanup EXIT

# A slow CI desktop must not fail the check: wait generously for windows and print the
# logs of every process when something does not appear, instead of a bare timeout.
fail() {
    echo "::error::Splash focus check ($mode): $1"
    for name in openbox compositor probe player; do
        [[ -s "$profile/$name.log" ]] && { echo "--- $name.log"; tail -20 "$profile/$name.log"; }
    done
    exit 1
}

# Poll for a visible window by exact name and print its id. Stop early if its process exits.
find_window() {
    local name=$1 seconds=$2 owner=${3:-} id
    for ((i=0; i<seconds*5; i++)); do
        id=$(xdotool search --onlyvisible --name "^$name\$" 2>/dev/null | head -1 || true)
        [[ -n $id ]] && { echo "$id"; return 0; }
        [[ -n $owner ]] && ! kill -0 "$owner" 2>/dev/null && return 1
        sleep 0.2
    done
    return 1
}

activate() {
    for ((attempt=0; attempt<5; attempt++)); do
        timeout 10 xdotool windowactivate --sync "$1" 2>/dev/null && return 0
        sleep 0.5
    done
    return 1
}

openbox >"$profile/openbox.log" 2>&1 &
xcompmgr >"$profile/compositor.log" 2>&1 &
for ((i=0; i<300; i++)); do
    xprop -root _NET_SUPPORTING_WM_CHECK 2>/dev/null | grep -q 'window id' && break
    sleep 0.1
done
xprop -root _NET_SUPPORTING_WM_CHECK 2>/dev/null | grep -q 'window id' || fail "window manager did not start"

# Start the independent helper window; restart it once if it exits before appearing.
probe=
for start in 1 2; do
    xmessage -name FocusProbe -title FocusProbe 'Independent test window' >>"$profile/probe.log" 2>&1 &
    probe_pid=$!
    probe=$(find_window FocusProbe 30 "$probe_pid") && break
    probe=
    kill "$probe_pid" 2>/dev/null || true
done
[[ -n $probe ]] || fail "FocusProbe window did not appear"
activate "$probe" || fail "FocusProbe window could not be activated"

setsid env -u CI LEGENDOFCAT_STARTUP_TRACE=1 "$image" >"$profile/player.log" 2>&1 &
app=$!
find_window 'Legend of Cat' 60 "$app" >/dev/null || fail "the game window did not appear within 60 seconds or the game exited"
expected=LegendOfCat
if [[ $mode == away ]]; then
    expected=FocusProbe
    activate "$probe" || fail "FocusProbe window could not be activated during startup"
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
