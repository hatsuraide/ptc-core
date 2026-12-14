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

### License selection — `license.ini`

`Ptc.License/LicenseManager.cs` carries the licensing edits recovered from the
patched `mathcad11/Ptc.Core.dll` (11.0.0.0), ported onto the 12.0.0.1 source,
and the reported license type now comes from a file instead of being hardcoded:

| member | stock 12.0.0.1 | this tree |
| --- | --- | --- |
| `HasValidLicense` get | `return _hasValidLicense == true` | `true`, or `false` when `license.ini` says `NoLicense` |
| `HasValidLicense` set | stores `value` | forces `_hasValidLicense = true` |
| `IsValidLicense()` | returns `_provider.HasLicense(...)` | a `false` result is turned into `true` |
| `DetermineLicenseType()` | goes straight to `_provider` | `license.ini` `type=`, else `Commercial` |
| `UpdateIsEducationalLicense()` | `_provider.IsAcademicLicense()` | true for `Education*` types from `license.ini` |

`Ptc.License/LicenseIni.cs` (new, internal) reads the file. Lookup order —
first file that exists wins:

1. `AppContext.BaseDirectory` (the directory `MathcadPrime.exe` runs from)
2. the directory `Ptc.Core.dll` sits in
3. the current working directory

Format (`license.ini.example` in the repo root):

```ini
# lines starting with # or ; are comments; sections like [license] are ignored
type = Commercial
```

`type` accepts any `LicenseType` name, case-insensitive:
`NoLicense`, `Trial`, `Education`, `EducationSub`, `EducationTerm`,
`Commercial`, `CommercialSub`, `CommercialTerm`. `NoLicense` also flips
`HasValidLicense` to false. Missing file, missing `type=` line, or an
unrecognised value → `Commercial`, which is what the hardcoded bypass did.

To change it while Mathcad is closed: drop `license.ini` next to
`MathcadPrime.exe`. To pick it up without restarting, call
`LicenseManager.Instance.ReapplyLicense()` (or use the in-app license refresh,
which re-reads it on every `UpdateLicenseStatus`).

### Stock baseline

Tag `stock-12.0.0.1` is the unmodified rebuild; `git diff stock-12.0.0.1` shows
the license delta on its own. `tools/regen.sh` restores the stock source, so
cherry-pick the patch commits again after regenerating.

## Notes

* Mathcad Prime 11 shipped `Ptc.Core` 11.0.0.0 targeting .NET Framework 4.8.
  Prime 12 moved to net8.0-windows. `docs/V11-VS-V12.md` lists the 299 members
  added and 46 dropped between the two.
* Decompiled with ILSpy 11.3 (`ilspycmd 11.3.0.10298`), reference paths set so
  PresentationCore types resolve.
