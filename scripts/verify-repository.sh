#!/usr/bin/env bash

set -euo pipefail

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "${repository_root}"

fail() {
    printf 'error: %s\n' "$1" >&2
    exit 1
}

is_safe_relative_path() {
    local path="$1"
    [[ -n "${path}" ]] &&
        [[ "${path}" != /* ]] &&
        [[ "${path}" != "." ]] &&
        [[ "${path}" != ".." ]] &&
        [[ "${path}" != ../* ]] &&
        [[ "${path}" != */../* ]] &&
        [[ "${path}" != */.. ]]
}

command -v jq >/dev/null 2>&1 || fail "jq is required"
command -v rg >/dev/null 2>&1 || fail "ripgrep is required"

required_root_files=(
    "README.md"
    "global.json"
    "Directory.Build.targets"
    "catalog.json"
    "AtomUI.ManualExamples.slnx"
    "docs/architecture.md"
)

for file in "${required_root_files[@]}"; do
    [[ -f "${file}" ]] || fail "missing root file: ${file}"
done

required_executables=(
    "scripts/build-entry.sh"
    "scripts/test-build-entry.sh"
)

for file in "${required_executables[@]}"; do
    [[ -x "${file}" ]] || fail "missing executable file: ${file}"
done

[[ ! -e "examples.manifest.json" ]] || fail "legacy examples.manifest.json is not allowed"
[[ ! -e "examples" ]] || fail "legacy examples directory is not allowed"
[[ -d "entries" ]] || fail "missing entries directory"
[[ ! -e "Directory.Packages.props" ]] || fail "root Directory.Packages.props is not allowed"

if find entries -type d \( -name bin -o -name obj \) -prune -o -name example.json -type f -print | grep -q .; then
    fail "legacy example.json is not allowed"
fi

jq -e '
    (keys == ["entries", "libraryKey", "schema"]) and
    .schema == "showcase-catalog-v1" and
    .libraryKey == "AtomUIManualExamples" and
    (.entries | type == "array" and length > 0) and
    (.entries | all(
        (keys - ["key","title","description","category","project","preview","source"] == []) and
        (.title | type == "string" and length > 0 and length <= 160) and
        (.preview | keys == ["minHeight", "minWidth"]) and
        (.preview.minWidth | type == "number" and floor == . and . >= 640 and . <= 1920) and
        (.preview.minHeight | type == "number" and floor == . and . >= 120 and . <= 1200) and
        (.source | keys == ["files", "primary"]) and
        (.source.files | length == (unique | length)) and
        (.key | type == "string" and length <= 64 and test("^[A-Za-z_][A-Za-z0-9_]*$")) and
        (.project | type == "string" and test("^entries/[^/]+(/[^/]+)*\\.csproj$")) and
        (.source.files | type == "array" and length > 0) and
        (.source.primary as $primary | .source.files | index($primary) != null)
    ))
' catalog.json >/dev/null || fail "invalid catalog.json"

entry_count=0
seen_keys=""

while IFS=$'\t' read -r key project_path; do
    entry_count=$((entry_count + 1))
    entry_dir="${project_path%/*}"
    project_file="${project_path##*/}"
    metadata_file="metadata.json"

    printf '%s\n' "${seen_keys}" | grep -Fqx "${key}" && fail "duplicate entry key: ${key}"
    seen_keys="${seen_keys}${key}"$'\n'

    is_safe_relative_path "${entry_dir}" || fail "unsafe entry directory: ${entry_dir}"
    [[ "${entry_dir}" == entries/* ]] || fail "entry must remain under entries/: ${entry_dir}"
    [[ -d "${entry_dir}" ]] || fail "missing entry directory: ${entry_dir}"
    [[ -f "${entry_dir}/${metadata_file}" ]] || fail "missing metadata: ${entry_dir}/${metadata_file}"
    [[ -f "${entry_dir}/${project_file}" ]] || fail "missing project: ${entry_dir}/${project_file}"

    metadata="${entry_dir}/${metadata_file}"
    metadata_key="$(jq -er '.key | select(test("^[A-Za-z_][A-Za-z0-9_]*$"))' "${metadata}")" ||
        fail "invalid metadata key: ${metadata}"
    [[ "${metadata_key}" == "${key}" ]] || fail "catalog and metadata key mismatch: ${key}"

    jq -e --slurpfile catalog catalog.json --arg prefix "${entry_dir}/" '
        . as $meta |
        ($catalog[0].entries[] | select(.key == $meta.key)) as $entry |
        .title == $entry.title and .description == $entry.description and
        .preview.width == $entry.preview.minWidth and .preview.height == $entry.preview.minHeight and
        ([.sources[] | $prefix + .path] == $entry.source.files) and
        ([.sources[] | select(.primary) | $prefix + .path] == [$entry.source.primary]) and
        .schemaVersion == 1 and
        (.title | type == "string" and length > 0) and
        (.description | type == "string") and
        (.entryControlType | type == "string" and length > 0) and
        (.preview.width | type == "number" and . > 0) and
        (.preview.height | type == "number" and . > 0) and
        (.preview.supportsDarkMode | type == "boolean") and
        (.sources | type == "array" and length > 0) and
        ([.sources[] | select(.primary == true)] | length == 1) and
        (.sources | all(
            (.path | type == "string" and length > 0) and
            (.displayName | type == "string" and length > 0) and
            (.language | type == "string" and length > 0) and
            (.primary | type == "boolean") and
            (.order | type == "number")
        )) and
        (has("sourceArchive") | not)
    ' "${metadata}" >/dev/null || fail "invalid metadata: ${metadata}"

    while IFS= read -r source_path; do
        is_safe_relative_path "${source_path}" || fail "unsafe source path: ${metadata}: ${source_path}"
        [[ -f "${entry_dir}/${source_path}" ]] || fail "missing source file: ${entry_dir}/${source_path}"
    done < <(jq -r '.sources[].path' "${metadata}")

    [[ -f "${entry_dir}/Program.cs" ]] || fail "missing Program.cs: ${entry_dir}"
    [[ -f "${entry_dir}/App.axaml" ]] || fail "missing App.axaml: ${entry_dir}"
    [[ -f "${entry_dir}/packages.lock.json" ]] || fail "missing packages.lock.json: ${entry_dir}"
    grep -Fq '<TargetFramework>net11.0-browser</TargetFramework>' "${project_path}" ||
        fail "example must target net11.0-browser: ${project_path}"
    jq -e '
        .dependencies as $targets |
        ($targets | keys == ["net11.0-browser1.0", "net11.0-browser1.0/browser-wasm"]) and
        ($targets["net11.0-browser1.0"]["Microsoft.NET.Sdk.WebAssembly.Pack"].resolved | startswith("11."))
    ' "${entry_dir}/packages.lock.json" >/dev/null ||
        fail "regenerate the .NET 11 browser lock file: ${entry_dir}"
    [[ -f "${entry_dir}/wwwroot/index.html" ]] || fail "missing Browser page: ${entry_dir}"
    [[ -f "${entry_dir}/wwwroot/main.js" ]] || fail "missing Browser startup script: ${entry_dir}"
    grep -Fq "splash-close" "${entry_dir}/wwwroot/main.js" ||
        fail "Browser startup must close the splash after runtime initialization: ${entry_dir}"

    grep -Fq '<PackageReference Include="AtomUI.Fonts.AlibabaSans" Version="6.3.2" />' \
        "${entry_dir}/${project_file}" ||
        fail "entries must reference the Alibaba Sans Latin font package: ${entry_dir}"
    grep -Fq '.WithFontAlibabaSans()' "${entry_dir}/Program.cs" ||
        fail "entries must register Alibaba Sans: ${entry_dir}"
    grep -Fq 'builder.WithDefaultFontFamily(AlibabaSansFontConstants.FontFamily);' \
        "${entry_dir}/Program.cs" ||
        fail "entries must use Alibaba Sans as the default font: ${entry_dir}"

    if grep -Fq 'Include="AtomUI.Fonts.AlibabaPuHuiTi"' "${entry_dir}/${project_file}"; then
        grep -Fq '.WithFontAlibabaPuHuiTi()' "${entry_dir}/Program.cs" ||
            fail "the Chinese fallback package must be registered: ${entry_dir}"
    fi
    if rg -n 'Noto[^"<]*CJK|Microsoft\.YaHei|Microsoft YaHei|PingFang' \
        "${entry_dir}/${project_file}" "${entry_dir}/"*.cs "${entry_dir}/"*.axaml >/dev/null; then
        fail "entries must not reference unregistered CJK fonts: ${entry_dir}"
    fi

    if grep -Eq '<ProjectReference([[:space:]]|>)' "${project_path}"; then
        fail "each example must build independently: ${project_path}"
    fi

    project_count="$(find "${entry_dir}" -maxdepth 1 -name '*.csproj' -type f | wc -l | tr -d ' ')"
    [[ "${project_count}" == "1" ]] || fail "each entry must contain exactly one executable project: ${entry_dir}"
done < <(jq -r '.entries[] | [.key, .project] | @tsv' catalog.json)

[[ ${entry_count} -gt 0 ]] || fail "no entries found"

metadata_count="$(find entries -type d \( -name bin -o -name obj \) -prune -o -name metadata.json -type f -print | wc -l | tr -d ' ')"
[[ "${metadata_count}" == "${entry_count}" ]] || fail "catalog entries and metadata.json count differ"

# Compare exact paths to catch missing, repeated and orphaned projects.
diff -u <(jq -r '.entries[].project' catalog.json | sort) \
    <(find entries -type d \( -name bin -o -name obj \) -prune -o -name '*.csproj' -type f -print | sort) ||
    fail "catalog and project directories differ"
diff -u <(jq -r '.entries[].project' catalog.json | sort) \
    <(dotnet sln AtomUI.ManualExamples.slnx list | tr '\\' '/' | grep '\.csproj$' | sort) ||
    fail "catalog and solution projects differ"

# Optional integration check against the deployed Worker parser, without starting a service.
if [[ -n "${SHOWCASE_WORKER_DLL:-}" ]]; then
    dotnet "${SHOWCASE_WORKER_DLL}" validate-catalog "${repository_root}" AtomUIManualExamples
fi
"${repository_root}/scripts/test-build-entry.sh"

printf 'Verified %d entry(s).\n' "${entry_count}"
