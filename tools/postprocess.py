#!/usr/bin/env python3
"""Turn an ilspycmd `-p` project dump of Ptc.Core.dll into something that builds.

ilspycmd gets the C# very close to source, but leaves a handful of things the
compiler is strict about:

  * x:Name is emitted as Name=, and the x:Name fields are emitted as plain
    fields in the code-behind -- which then collide with the fields the markup
    compiler generates.
  * IComponentConnector.Connect / _contentLoaded are emitted as hand-written
    members, which collide with the generated ones.
  * a few PresentationCore types fail to resolve, so ILSpy prints `Nullable`
    with no type argument, and a couple of casts and namespace qualifiers go
    missing.
  * the decompiled csproj points at absolute HintPaths from the machine that
    ran the decompile.

Everything here is mechanical. Rerun it after a fresh decompile instead of
hand-patching the output.

Decompile with a reference path set, otherwise ILSpy cannot resolve
PresentationCore and emits `Nullable` instead of `FontWeight?` everywhere:

    ilspycmd -p -o . \\
        -r /usr/share/dotnet/packs/Microsoft.NETCore.App.Ref/8.0.33/ref/net8.0 \\
        -r ~/.nuget/packages/microsoft.windowsdesktop.app.ref/8.0.33/ref/net8.0 \\
        -r "$MATHCAD_DIR" "$MATHCAD_DIR/Ptc.Core.dll"

Usage: python3 tools/postprocess.py <project-dir>
"""
import os
import re
import shutil
import sys

# --------------------------------------------------------------- xaml / cs

CONNECTOR_TAIL_RE = re.compile(
    r'\n\t\[DebuggerNonUserCode\]\n\t\[GeneratedCode\("PresentationBuildTasks".*$',
    re.S)

# (path, old, new). Exact strings from ilspycmd's output; each must match once.
FIXUPS = [
    # ILSpy prints `Nullable` bare where it cannot resolve the type argument.
    ('Ptc.PersistentData/oleObjectRegionType.cs',
     'public Nullable FakeOleViewportSize { get; set; }',
     'public Size? FakeOleViewportSize { get; set; }'),
    ('Ptc.PersistentData/oleObjectRegionType.cs',
     'Nullable fakeOleViewportSize = FakeOleViewportSize;',
     'Size? fakeOleViewportSize = FakeOleViewportSize;'),
    ('Ptc/Discrete2DCoordinateConverter.cs',
     '\t\t\tNullable val = value as Nullable;',
     '\t\t\tSize? val = value as Size?;'),
    ('Ptc.Wpf/ImageUtils.cs',
     'Visual rootVisual = null, Nullable bounds = null)',
     'Visual rootVisual = null, Rect? bounds = null)'),
    ('Ptc.Wpf/ImageUtils.cs',
     'Visual rootVisual, Nullable bounds)',
     'Visual rootVisual, Rect? bounds)'),
    ('Ptc.Wpf/ImageUtils.cs',
     '\t\t\tNullable val = null;',
     '\t\t\tSize? val = null;'),

    # GDI+ and WPF both define Size/Point/Brush/Color; ILSpy adds both usings.
    # Every GDI+ use in these two files is already fully qualified, so drop it.
    ('Ptc.Wpf/ImageUtils.cs', 'using System.Drawing;\n', ''),
    ('Ptc.Wpf/WpfUtils.cs', 'using System.Drawing;\n', ''),
    ('Ptc.Wpf/WpfUtils.cs',
     'using System.Windows;\n',
     'using System.Windows;\nusing Point = System.Windows.Point;\nusing Size = System.Windows.Size;\n'),
    ('Ptc.Wpf/WindowLocatedRelativelyToPositionProvider.cs',
     'using System.Windows;\n',
     'using System.Windows;\nusing Point = System.Windows.Point;\n'),

    # RenderTargetBitmap takes int pixels; the conv.i4 is lost in decompilation.
    ('Ptc.Wpf/ImageUtils.cs',
     'new RenderTargetBitmap(size.Width, size.Height, dpiX, dpiY, PixelFormats.Pbgra32)',
     'new RenderTargetBitmap((int)size.Width, (int)size.Height, dpiX, dpiY, PixelFormats.Pbgra32)'),

    # This one file really does mix WPF points with WinForms screen maths.
    ('Ptc.Wpf/WindowLocatedRelativelyToPositionProvider.cs',
     'if (sizeInfo.PreviousSize == default(Size))',
     'if (sizeInfo.PreviousSize == default(System.Windows.Size))'),
    ('Ptc.Wpf/WindowLocatedRelativelyToPositionProvider.cs',
     '''			Point point = new Point(Convert.ToInt32(popupLocationPoint.X), Convert.ToInt32(popupLocationPoint.Y));
			return Screen.FromPoint(point).WorkingArea.Contains(new Rectangle(point, new Size(Convert.ToInt32(ActualWidth * dpiFactor.DpiFactorX), Convert.ToInt32(ActualHeight * dpiFactor.DpiFactorY))));''',
     '''			System.Drawing.Point point = new System.Drawing.Point(Convert.ToInt32(popupLocationPoint.X), Convert.ToInt32(popupLocationPoint.Y));
			return Screen.FromPoint(point).WorkingArea.Contains(new System.Drawing.Rectangle(point, new System.Drawing.Size(Convert.ToInt32(ActualWidth * dpiFactor.DpiFactorX), Convert.ToInt32(ActualHeight * dpiFactor.DpiFactorY))));'''),

    # System.Drawing.Icon after the using was dropped.
    ('Ptc.Wpf/ImageUtils.cs',
     'GetImageSourceFromIcon(Icon icon',
     'GetImageSourceFromIcon(System.Drawing.Icon icon'),
    ('Ptc.Wpf/ImageUtils.cs',
     'public static Icon MessageBoxImageToIcon',
     'public static System.Drawing.Icon MessageBoxImageToIcon'),
    ('Ptc.Wpf/ImageUtils.cs',
     '\t\tIcon result = null;',
     '\t\tSystem.Drawing.Icon result = null;'),
    ('Ptc.Wpf/ImageUtils.cs',
     'result = SystemIcons.',
     'result = System.Drawing.SystemIcons.', 7),
]


def fix_xaml_names(path):
    """x:Name, not Name: only x:Name gets a field in the generated half."""
    with open(path, 'r', encoding='utf-8-sig') as f:
        src = f.read()
    src = src.replace(' Name="MessageContainer"', ' x:Name="MessageContainer"')
    src = src.replace(' Name="okButton"', ' x:Name="okButton"')
    with open(path, 'w', encoding='utf-8') as f:
        f.write(src)


def strip_generated_connector(path):
    with open(path, 'r', encoding='utf-8-sig') as f:
        src = f.read()
    src = src.replace(
        'public partial class ScrollableMessageBox : Window, IComponentConnector',
        'public partial class ScrollableMessageBox : Window')
    src = src.replace(
        'public partial class FunctionalitiesLimitationDictionary : ResourceDictionary, IComponentConnector',
        'public partial class FunctionalitiesLimitationDictionary : ResourceDictionary')
    m = CONNECTOR_TAIL_RE.search(src)
    if m:
        src = src[:m.start()].rstrip() + '\n}\n'
    src = re.sub(r'\n\tinternal TextBox MessageContainer;\n', '\n', src)
    src = re.sub(r'\n\tinternal Button okButton;\n', '\n', src)
    with open(path, 'w', encoding='utf-8') as f:
        f.write(src)


def apply_fixups(root):
    by_file = {}
    for entry in FIXUPS:
        path, old, new = entry[0], entry[1], entry[2]
        want = entry[3] if len(entry) > 3 else 1
        by_file.setdefault(path, []).append((old, new, want))

    for path, subs in by_file.items():
        full = os.path.join(root, path)
        with open(full, 'r', encoding='utf-8-sig') as f:
            src = f.read()
        for old, new, want in subs:
            if src.count(old) != want:
                raise SystemExit(
                    f'{path}: expected {want} occurrence(s) of {old!r}, '
                    f'found {src.count(old)}')
            src = src.replace(old, new)
        with open(full, 'w', encoding='utf-8') as f:
            f.write(src)


CSPROJ = '''<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <AssemblyName>Ptc.Core</AssemblyName>
    <RootNamespace></RootNamespace>
    <TargetFramework>net8.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <UseWindowsForms>true</UseWindowsForms>
    <GenerateAssemblyInfo>false</GenerateAssemblyInfo>
    <LangVersion>12.0</LangVersion>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
    <CheckForOverflowUnderflow>false</CheckForOverflowUnderflow>
    <!-- Lets a Linux/macOS host compile the Windows desktop target. -->
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <!-- The shipped assembly carries PTC's strong name. Public-signing with the
         extracted public key keeps the assembly identity (token c6e6b6be0a20486f)
         so references and GetPublicKeyToken() checks still match. It is not a
         valid signature: .NET 8 does not verify, .NET Framework would reject it. -->
    <SignAssembly>true</SignAssembly>
    <PublicSign>true</PublicSign>
    <AssemblyOriginatorKeyFile>Ptc.Core.pubkey.snk</AssemblyOriginatorKeyFile>
    <Deterministic>true</Deterministic>
    <DebugType>portable</DebugType>
  </PropertyGroup>

  <!-- tools/ holds helper projects; keep them out of this assembly. -->
  <ItemGroup>
    <Compile Remove="tools/**" />
    <None Remove="tools/**" />
    <EmbeddedResource Remove="tools/**" />
  </ItemGroup>

  <!-- Embedded schemas. Logical names are what the runtime asks for by string. -->
  <ItemGroup>
    <EmbeddedResource Include="Ptc.Mathcad14.schema.math10.xsd" LogicalName="Ptc.Mathcad14.schema.math10.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.math20.xsd" LogicalName="Ptc.Mathcad14.schema.math20.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.Math30.xsd" LogicalName="Ptc.Mathcad14.schema.Math30.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.provenance10.xsd" LogicalName="Ptc.Mathcad14.schema.provenance10.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.units10.xsd" LogicalName="Ptc.Mathcad14.schema.units10.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.unitsystem20.xsd" LogicalName="Ptc.Mathcad14.schema.unitsystem20.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.unitsystem30.xsd" LogicalName="Ptc.Mathcad14.schema.unitsystem30.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.worksheet10.xsd" LogicalName="Ptc.Mathcad14.schema.worksheet10.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.worksheet20.xsd" LogicalName="Ptc.Mathcad14.schema.worksheet20.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.worksheet30.xsd" LogicalName="Ptc.Mathcad14.schema.worksheet30.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.SimpleTypes.xsd" LogicalName="Ptc.Schemas.Mathcad.SimpleTypes.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.DoublinCore.dc.xsd" LogicalName="Ptc.Schemas.DoublinCore.dc.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.DoublinCore.dcmitype.xsd" LogicalName="Ptc.Schemas.DoublinCore.dcmitype.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.DoublinCore.dcterms.xsd" LogicalName="Ptc.Schemas.DoublinCore.dcterms.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.app.xsd" LogicalName="Ptc.Schemas.Mathcad.app.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.calculation10.xsd" LogicalName="Ptc.Schemas.Mathcad.calculation10.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.integration10.xsd" LogicalName="Ptc.Schemas.Mathcad.integration10.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.Math50.xsd" LogicalName="Ptc.Schemas.Mathcad.Math50.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.presentation10.xsd" LogicalName="Ptc.Schemas.Mathcad.presentation10.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.provenance10.xsd" LogicalName="Ptc.Schemas.Mathcad.provenance10.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.result10.xsd" LogicalName="Ptc.Schemas.Mathcad.result10.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.units10.xsd" LogicalName="Ptc.Schemas.Mathcad.units10.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.Mathcad.worksheet50.xsd" LogicalName="Ptc.Schemas.Mathcad.worksheet50.xsd" />
    <EmbeddedResource Include="Ptc.Schemas.OpenPackagingConventions_XMLSchema.opc-coreProperties.xsd" LogicalName="Ptc.Schemas.OpenPackagingConventions_XMLSchema.opc-coreProperties.xsd" />
    <EmbeddedResource Include="Ptc.Mathcad14.schema.worksheet30.xsx" LogicalName="Ptc.Mathcad14.schema.worksheet30.xsx" />
    <EmbeddedResource Include="Ptc.Core.AppVersion.json" LogicalName="Ptc.Core.AppVersion.json" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="System.Configuration.ConfigurationManager" Version="8.0.0" />
    <PackageReference Include="System.IO.Packaging" Version="8.0.0" />
  </ItemGroup>

  <ItemGroup>
    <Reference Include="System.Printing" />
    <Reference Include="ReachFramework" />
  </ItemGroup>

</Project>
'''


def main(root):
    fix_xaml_names(os.path.join(root, 'Ptc.UI', 'ScrollableMessageBox.xaml'))
    strip_generated_connector(
        os.path.join(root, 'Ptc.UI', 'ScrollableMessageBox.xaml.cs'))
    strip_generated_connector(
        os.path.join(root, 'Ptc.FunctionalitiesLimitation',
                     'FunctionalitiesLimitationDictionary.xaml.cs'))
    apply_fixups(root)

    with open(os.path.join(root, 'Ptc.Core.csproj'), 'w', encoding='utf-8') as f:
        f.write(CSPROJ)

    # ilspycmd leaves empty folders behind for resources it moved out of the
    # source tree; nothing in the project points at them.
    for empty in ('ui', 'functionalitieslimitation'):
        d = os.path.join(root, empty)
        if os.path.isdir(d) and not os.listdir(d):
            os.rmdir(d)

    for junk in ('obj', 'bin'):
        d = os.path.join(root, junk)
        if os.path.isdir(d):
            shutil.rmtree(d)


if __name__ == '__main__':
    main(sys.argv[1] if len(sys.argv) > 1 else '.')
    print('postprocess: ok')
