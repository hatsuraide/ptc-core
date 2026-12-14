# Parity check — rebuilt vs shipped Ptc.Core.dll

Everything below was run against the shipped Mathcad Prime 12.0.0.1
`Ptc.Core.dll` and the `Release` build of this tree.

## Build

```
dotnet build -c Release Ptc.Core.csproj
Build succeeded.
```

170 warnings, 0 errors. All decompiler-shaped:

| code | count | what |
| --- | --- | --- |
| CS8632 | 36 | `Type?` annotations ILSpy recovered, in a nullable-disabled context |
| CS8981 | 20 | lowercase type names from the generated schemas (`worksheet`, `footer`, `matrix`, ...) |
| CS0649 | 14 | fields only assigned through reflection or XML deserialisation |
| CS0660 / CS0661 | 2 | `==`/`Equals` overrides on types without `GetHashCode` (as shipped) |
| CS0219 / CS0169 / CS0067 / CS0253 / CS0618 / CS9195 | 1 each | unused locals, unused fields, unused events, reference comparison, obsolete `ProhibitDtd`, `in`-parameter closure |

## API surface

`tools/apicheck` decodes every type definition and every public/protected
member signature (fields, methods with fully decoded parameter and return
types, properties, events) and diffs the two assemblies:

```
9127 expected members, 9130 rebuilt, 0 missing, 3 added
```

Every type, field, method (with decoded parameter and return types), property
and event the shipped assembly exposes is present in the rebuild. The 3 added
members are `Ptc.License.LicenseIni` (type, `FileName`, `Read()`) — the
internal `license.ini` reader added on top of the stock rebuild.
`XamlGeneratedNamespace.GeneratedInternalTypeHelper`, which the WPF markup
compiler emits as needed, is filtered out by the tool as a compiler artefact.

## Type list

583 declared types in each, differing only in the names of compiler-generated
closures (`<>c__DisplayClass*`, `<>d__*`) that the decompiler renumbers. No
declared type is missing.

## Assembly identity

| | shipped | rebuilt |
| --- | --- | --- |
| Version | 12.0.0.1 | 12.0.0.1 |
| Public key | 160 bytes | 160 bytes |
| Public key token | `c6e6b6be0a20486f` | `c6e6b6be0a20486f` |

The rebuild is **public-signed**: the original public key is embedded, the
signature blob is a placeholder. .NET 8 does not verify signatures, so the
assembly loads and identifies identically. A host that does verify will reject
it — only PTC can produce a valid signature.

## Embedded resources

| resource | shipped | rebuilt |
| --- | --- | --- |
| `Ptc.Core.g.resources` | `functionalitieslimitation/functionalitieslimitationdictionary.baml`, `ui/scrollablemessagebox.baml` | same two entries, paths derived from the source folders |
| schemas | 25 entries under their original logical names | same 25 |
| `Ptc.Core.AppVersion.json` | present | present |

The BAML resource paths differ in their leading directory only because the
decompiled XAML lives in `Ptc.FunctionalitiesLimitation/` and `Ptc.UI/` rather
than `functionalitieslimitation/` and `ui/`. Both the resource name and the URI
the generated `InitializeComponent` loads are derived from the same path, so
they stay consistent with each other; nothing else in the install references
those names (checked across all DLLs and EXEs in the Mathcad directory).

## Not verified

* **Runtime behaviour.** No Windows host was available here, so the rebuilt DLL
  has not been loaded by `MathcadPrime.exe`. The static checks above prove the
  surface matches; they do not prove every method body does.
* **Dropped PDB names.** Locals and parameters are named from metadata where
  present, otherwise synthesised. Stack traces and call stacks will read
  differently from the shipped DLL's.
