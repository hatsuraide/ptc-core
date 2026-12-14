# Ptc.Core 12.0.0.1 — decompiled, buildable

Source tree for `Ptc.Core.dll` as shipped with **PTC Mathcad Prime 12.0.0.1**
(`AssemblyVersion 12.0.0.1`, strong-name token `c6e6b6be0a20486f`),
recovered from the shipped binary and rebuilt into a normal MSBuild project.

It is here so the library can be read, patched and recompiled instead of
hex-edited. 639 source files, 583 types, no stubs: what compiles is the whole
assembly.

```
Ptc.Core.csproj                  SDK-style project, net8.0-windows (WPF + WinForms)
Properties/AssemblyInfo.cs       version 12.0.0.1, build id, InternalsVisibleTo
Ptc/  Ptc.Core/  Ptc.Wpf/  ...   the decompiled sources (namespace folders)
Ptc.UI/*.xaml                    the two XAML files, re-emitted for the compiler
Ptc.*.xsd  *.xsx                 embedded XML schemas (logical names preserved)
app.config                       user settings keys
Ptc.Core.pubkey.snk              PTC public key, used for public signing
docs/PARITY.md                   what the rebuild was verified against
docs/V11-VS-V12.md               API delta between Prime 11 and Prime 12
tools/postprocess.py             decompiled-output fixups (see below)
tools/apicheck/                  API surface diff tool
tools/regen.sh                   decompile + postprocess from the shipped DLL
```

## Build

```sh
dotnet build -c Release Ptc.Core.csproj
```

Works on Linux, macOS and Windows. `EnableWindowsTargeting` lets a non-Windows
host compile the Windows desktop target; the output still only *runs* on
Windows.

Output: `bin/Release/net8.0-windows/Ptc.Core.dll` plus `Ptc.Core.dll.config`
(the app.config renamed by the SDK — Mathcad expects that file next to the DLL).

## Editing

Sources are plain C# — change a method, build, drop the DLL in next to
`MathcadPrime.exe`. A few things to know:

* **Assembly identity.** The shipped DLL is strong-name signed. This project
  public-signs with the extracted public key, so the assembly name, version and
  token match the original. That is enough for .NET 8, which does not verify
  signatures. It is *not* a valid signature — anything that actually verifies
  (older .NET Framework hosts, some installers) will reject it.
* **Embedded resources.** The 25 schemas and `Ptc.Core.AppVersion.json` are
  embedded under their original logical names; the runtime asks for them by
  string. Don't rename them.
* **XAML.** `Ptc.FunctionalitiesLimitation/FunctionalitiesLimitationDictionary.xaml`
  is a 877-entry table keyed by `EnumFunctionalityKey` values, and
  `Ptc.UI/ScrollableMessageBox.xaml` is a small dialog. Both are regenerated
  from BAML each time the tree is decompiled — edit them in a branch, not in
  the decompiler output.
* **Decompiled code is not the original source.** Field and local names are
  recovered from metadata where possible, otherwise synthetic (`val`, `flag`,
  `num2`). Behaviour is equivalent, structure is not identical. Compiler
  generated closure classes get renumbered, so the type list differs by a few
  `<>c__DisplayClass` names.

## Regenerating from the shipped DLL

`tools/regen.sh` reruns the whole pipeline (ILSpy project decompile with the
reference assemblies, then `tools/postprocess.py` for the parts ILSpy cannot
emit validly). Point it at a Mathcad Prime 12.0.0.1 install:

```sh
./tools/regen.sh "/path/to/Mathcad Prime 12.0.0.1"
```

The tree in this repo was produced by exactly that script — running it against
the same DLL reproduces these files byte for byte.

## Verifying a build

`tools/apicheck` dumps every public/protected type, field, method, property and
event (decoded signatures) and diffs two assemblies:

```sh
dotnet run --project tools/apicheck -- \
    "/path/to/original/Ptc.Core.dll" bin/Release/net8.0-windows/Ptc.Core.dll
```

Last run against the shipped DLL: **9127 expected members, 0 missing**, and 7
added — `XamlGeneratedNamespace.GeneratedInternalTypeHelper`, which the WPF
markup compiler emits for every XAML assembly. Details in `docs/PARITY.md`.

## Local patches

Everything below is configured from one file, `Ptc.Core.ini` (see
`Ptc.Core.ini.example`). Lookup order, first file that exists wins:

1. the path in the `PTC_CORE_CONFIG` environment variable
2. `Ptc.Core.ini` next to `MathcadPrime.exe`, next to `Ptc.Core.dll`, or in
   the current directory

There is no `license.ini` fallback any more — one file, one name.

### License — `[license]`

`Ptc.License/LicenseManager.cs` carries the licensing edits recovered from the
patched 11.0.0.0 `Ptc.Core.dll`, with the provider cut out entirely:

| member | stock 12.0.0.1 | this tree |
| --- | --- | --- |
| `IsValidLicense()` | asks `_provider.HasLicense(...)` | always `true`; the provider is never consulted |
| `HasValidLicense` get | `return _hasValidLicense == true` | `true`, or `false` when the ini says `NoLicense` |
| `HasValidLicense` set | stores `value` | forces `_hasValidLicense = true` |
| `DetermineLicenseType()` | derives from provider data | ini `type`, else `Commercial` |
| `UpdateIsEducationalLicense()` | `_provider.IsAcademicLicense()` | true for the `Education*` types |
| `UpdateIssueDate()` | provider | today − `issue_days_ago` (default 7) |
| `UpdateExpirationDate()` | provider | today + `valid_days` (default 365) |
| `UpdateProductCodeAndDerivedValues()` / `UpdateServiceContractNumber()` / `UpdateLicenseBorrowStatus()` | provider | cleared / `CannotBorrow` |
| `RefreshLicense()` | provider round trip | re-dates the rolling window, returns `true` |
| `LaunchLicenseWizardAtStartupIfNeeded()` | opens the wizard when unset | no-op when the ini names a type |

The validity window is relative to today, so it resets every day and on every
hourly refresh: issued one week ago, expiring one year from now, never aging.

```ini
[license]
type = Commercial        ; NoLicense | Trial | Education | EducationSub |
                         ; EducationTerm | Commercial | CommercialSub | CommercialTerm
issue_days_ago = 7
valid_days = 365
```

`NoLicense` reports the build as unlicensed (`HasValidLicense = false`).
Missing file, missing `type=`, or an unknown value falls back to `Commercial`.

### Discord Rich Presence — `[discord]`

`Ptc.Core/DiscordPresence.cs` (new, internal) starts from a
`[ModuleInitializer]` as soon as the assembly loads, on a background thread,
and reconnects by itself. It speaks the Discord IPC protocol directly — no
library, no Discord SDK: 8-byte little-endian frame header (opcode, length),
`HANDSHAKE` (`{"v":1,"client_id":...}`), then `SET_ACTIVITY` every 20 s with
the process start timestamp.

```ini
[discord]
enabled = true
application_id = 1582098569463201885
details = PTC Mathcad Prime
state = file               ; file | off | literal text
# state = Engineering calculations
# large_image = ptc        ; asset key uploaded for the Discord application
# large_text = PTC Mathcad Prime
# socket = /run/user/1000/discord-ipc-0   ; optional, pin the IPC endpoint
```

`state = file` reads the main window title on every update and sends the
worksheet name (`worksheet.mcdx`, `Untitled`) as the presence state, so the
Discord card follows whatever is open. `off` omits the line, anything else is
sent verbatim.

Endpoint probing: the configured `socket`, then `discord-ipc-0..9` in
`$XDG_RUNTIME_DIR` and `$WINE_HOST_XDG_RUNTIME_DIR`, then `/run/user/*` (found
by listing `Z:\run\user`, because Wine hides `XDG_RUNTIME_DIR` from the
Windows environment), then `/tmp`; named pipes `\\.\pipe\discord-ipc-N` are
tried only when not running under Wine. From inside Wine the host Discord's
Unix socket is reachable directly — Wine forwards `AF_UNIX`.

### Debug log — `[debug]`

```ini
[debug]
log = /tmp/ptc-core.log
```

One line per event from both subsystems — ini source, licence type/dates,
Discord connect, handshake and the activity reply. Off when unset.

### Stock baseline

Tag `stock-12.0.0.1` is the unmodified rebuild; `git diff stock-12.0.0.1` shows
the full delta on its own. `tools/regen.sh` restores the stock source, so
cherry-pick the patch commits again after regenerating.

## Notes

* Mathcad Prime 11 shipped `Ptc.Core` 11.0.0.0 targeting .NET Framework 4.8.
  Prime 12 moved to net8.0-windows. `docs/V11-VS-V12.md` lists the 299 members
  added and 46 dropped between the two.
* Decompiled with ILSpy 11.3 (`ilspycmd 11.3.0.10298`), reference paths set so
  PresentationCore types resolve.
