#!/usr/bin/env bash
# Safely deploy one immutable API bundle after checking host headroom.
set -Eeuo pipefail

usage() {
    echo "Usage: $0 RELEASE_NAME PREVIOUS_RELEASE_NAME ARCHIVE MANIFEST ARCHIVE_SHA256 DLL_SHA256" >&2
    exit 64
}
[[ $# -eq 6 ]] || usage
release_name=$1
previous_name=$2
archive=$3
manifest=$4
archive_sha=$5
dll_sha=$6
[[ $release_name =~ ^api-[A-Za-z0-9._-]+$ && $previous_name =~ ^api-[A-Za-z0-9._-]+$ ]] || usage
[[ $archive_sha =~ ^[A-Fa-f0-9]{64}$ && $dll_sha =~ ^[A-Fa-f0-9]{64}$ ]] || usage
[[ -f $archive && -f $manifest ]] || { echo 'Archive or manifest is missing.' >&2; exit 66; }
[[ $(id -u) -eq 0 ]] || { echo 'Run this script as root.' >&2; exit 77; }

base=/opt/astatradon
release="$base/releases/$release_name"
previous="$base/releases/$previous_name"
rollback="$base/current.rollback-${release_name}"
backup="$base/backups/${release_name}"
incoming="$base/releases/.incoming-${release_name}"
active="$base/current"
[[ -d $previous && $(readlink -f "$active") == "$previous" ]] || { echo 'Active API is not the expected previous release.' >&2; exit 65; }
[[ -d $previous && -x $previous/AstatRadon.Server && -f $previous/AstatRadon.Server.dll ]] || { echo 'Previous release is not runnable.' >&2; exit 65; }
[[ ! -e $release && ! -e $incoming && ! -e $backup && ! -e $rollback ]] || { echo 'Release, incoming path, backup, or rollback link already exists.' >&2; exit 73; }
systemctl is-active --quiet postgresql@18-main.service || { echo 'PostgreSQL is not active; refusing deployment.' >&2; exit 69; }
systemctl is-active --quiet astatradon-api.service || { echo 'API is not active; refusing deployment.' >&2; exit 69; }

mem_kb=$(awk '/^MemAvailable:/ {print $2}' /proc/meminfo)
disk_kb=$(df -Pk "$base" | awk 'NR==2 {print $4}')
[[ $mem_kb =~ ^[0-9]+$ && $disk_kb =~ ^[0-9]+$ ]] || { echo 'Could not read host capacity.' >&2; exit 70; }
printf 'Preflight: MemAvailable=%s KiB; free disk=%s KiB\n' "$mem_kb" "$disk_kb"
if (( mem_kb < 360448 )); then echo 'Refusing deployment: at least 352 MiB available memory is required.' >&2; exit 75; fi
if (( disk_kb < 1048576 )); then echo 'Refusing deployment: at least 1 GiB free disk is required.' >&2; exit 75; fi
[[ $(sha256sum "$archive" | awk '{print $1}') == "${archive_sha,,}" ]] || { echo 'Archive SHA-256 mismatch.' >&2; exit 65; }

mkdir -m 700 "$incoming"
cleanup_incoming() { [[ -d $incoming ]] && rm -rf -- "$incoming"; }
trap cleanup_incoming EXIT
python3 - "$archive" "$incoming" <<'PY'
import pathlib, sys, zipfile
archive, destination = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
with zipfile.ZipFile(archive) as bundle:
    for member in bundle.infolist():
        path = pathlib.PurePosixPath(member.filename)
        if path.is_absolute() or '..' in path.parts or not (path.parts[0] == 'api' or path.parts == ('api-manifest.json',)):
            raise SystemExit('Unsafe or unexpected bundle path: ' + member.filename)
    bundle.extractall(destination)
PY
python3 - "$incoming" "$manifest" "$dll_sha" <<'PY'
import hashlib, json, pathlib, sys
root = pathlib.Path(sys.argv[1]) / 'api'
embedded_manifest = pathlib.Path(sys.argv[1]) / 'api-manifest.json'
external_manifest = pathlib.Path(sys.argv[2])
if embedded_manifest.read_bytes() != external_manifest.read_bytes():
    raise SystemExit('External manifest differs from the checksum-pinned archive manifest')
manifest = json.loads(embedded_manifest.read_text(encoding='utf-8-sig'))
expected = {entry['path']: entry for entry in manifest['files']}
actual = {p.relative_to(root).as_posix(): p for p in root.rglob('*') if p.is_file()}
if set(actual) != set(expected): raise SystemExit('API release inventory differs from manifest')
if any(path.suffix.lower() == '.pdb' for path in actual.values()): raise SystemExit('PDB files are not allowed in production')
for name, path in actual.items():
    entry = expected[name]
    if path.stat().st_size != entry['size'] or hashlib.sha256(path.read_bytes()).hexdigest() != entry['sha256']:
        raise SystemExit('API release checksum mismatch: ' + name)
apphost = root / 'AstatRadon.Server'
dll = root / 'AstatRadon.Server.dll'
if not apphost.is_file() or not dll.is_file(): raise SystemExit('API apphost or DLL is missing')
if hashlib.sha256(dll.read_bytes()).hexdigest() != sys.argv[3].lower(): raise SystemExit('API DLL SHA-256 mismatch')
PY
rm -- "$incoming/api-manifest.json"
chmod 755 "$incoming/api/AstatRadon.Server"
chown -R astatradon:astatradon "$incoming/api"
mkdir -m 700 "$backup"
printf '%s\n' "$previous" > "$backup/previous-target.txt"
sha256sum "$previous/AstatRadon.Server.dll" > "$backup/previous-server-dll.sha256"
chmod 600 "$backup"/*
ln -s "$previous" "$rollback"
mv "$incoming/api" "$release"
rmdir "$incoming"
trap - EXIT

switch_back() {
    ln -sfn "$previous" "$base/current.next-rollback-${release_name}"
    mv -Tf "$base/current.next-rollback-${release_name}" "$active"
    timeout 60 systemctl restart astatradon-api.service || true
}
ln -s "$release" "$base/current.next-${release_name}"
mv -Tf "$base/current.next-${release_name}" "$active"
if ! timeout 60 systemctl restart astatradon-api.service; then switch_back; exit 1; fi

ready=false
for attempt in $(seq 1 30); do
    if curl --silent --show-error --fail --connect-timeout 2 --max-time 5 https://astatradon.online/health -o /tmp/api-release-health.json; then
        if python3 - "$dll_sha" <<'PY'
import json, pathlib, sys
health=json.loads(pathlib.Path('/tmp/api-release-health.json').read_text())
raise SystemExit(0 if health.get('status') == 'ready' and health.get('buildHash','').lower() == sys.argv[1].lower() else 1)
PY
        then ready=true; break; fi
    fi
    sleep 1
done
if [[ $ready != true ]] || [[ $(curl --silent --output /dev/null --write-out '%{http_code}' --connect-timeout 2 --max-time 5 https://astatradon.online/) != 200 ]] || \
   [[ $(curl --silent --output /dev/null --write-out '%{http_code}' --connect-timeout 2 --max-time 5 https://astatradon.online/intelligence/) != 200 ]]; then
    switch_back
    exit 1
fi
systemctl is-active --quiet postgresql@18-main.service || { switch_back; exit 1; }
printf 'ACTIVE=%s\n' "$(readlink -f "$active")"
printf 'ROLLBACK=%s\n' "$(readlink -f "$rollback")"
printf 'DLL='; sha256sum "$release/AstatRadon.Server.dll"
python3 - <<'PY'
import json, pathlib
print('HEALTH=' + json.dumps(json.loads(pathlib.Path('/tmp/api-release-health.json').read_text()), ensure_ascii=False))
PY
