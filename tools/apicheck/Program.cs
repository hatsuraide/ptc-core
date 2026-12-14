using System.Collections.Generic;
// Dumps the externally visible API surface of an assembly and diffs two of them.
// Used to prove a rebuilt Ptc.Core still exposes everything the shipped one does.
using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace ApiCheck;

internal sealed class TypeNameProvider : ISignatureTypeProvider<string, object?>
{
    public string GetArrayType(string elementType, ArrayShape shape) =>
        elementType + "[" + new string(',', shape.Rank - 1) + "]";

    public string GetByReferenceType(string elementType) => elementType + "&";

    public string GetFunctionPointerType(MethodSignature<string> signature) => "fnptr";

    public string GetGenericInstantiation(string genericType, ImmutableArray<string> typeArguments) =>
        genericType + "<" + string.Join(",", typeArguments) + ">";

    public string GetGenericMethodParameter(object? genericContext, int index) => "!!" + index;

    public string GetGenericTypeParameter(object? genericContext, int index) => "!" + index;

    public string GetModifiedType(string modifier, string unmodifiedType, bool isRequired) =>
        unmodifiedType;

    public string GetPinnedType(string elementType) => elementType;

    public string GetPointerType(string elementType) => elementType + "*";

    public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode.ToString();

    public string GetSZArrayType(string elementType) => elementType + "[]";

    public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
    {
        var td = reader.GetTypeDefinition(handle);
        var ns = reader.GetString(td.Namespace);
        return (ns.Length == 0 ? "" : ns + ".") + reader.GetString(td.Name);
    }

    public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
    {
        var tr = reader.GetTypeReference(handle);
        var ns = reader.GetString(tr.Namespace);
        return (ns.Length == 0 ? "" : ns + ".") + reader.GetString(tr.Name);
    }

    public string GetTypeFromSpecification(MetadataReader reader, object? genericContext,
        TypeSpecificationHandle handle, byte rawTypeKind) =>
        reader.GetTypeSpecification(handle).DecodeSignature(this, genericContext);
}

internal static class Program
{
    private const BindingFlags Members =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    private static bool Visible(MethodAttributes a) =>
        (a & MethodAttributes.MemberAccessMask) is MethodAttributes.Public
            or MethodAttributes.Family or MethodAttributes.FamORAssem;

    private static bool Visible(FieldAttributes a) =>
        (a & FieldAttributes.FieldAccessMask) is FieldAttributes.Public
            or FieldAttributes.Family or FieldAttributes.FamORAssem;

    private static bool IsCompilerGenerated(MetadataReader reader, CustomAttributeHandleCollection attrs)
    {
        foreach (var h in attrs)
        {
            var ca = reader.GetCustomAttribute(h);
            var name = ca.Constructor.Kind == HandleKind.MemberReference
                ? reader.GetMemberReference((MemberReferenceHandle)ca.Constructor).Parent
                : default(EntityHandle);
            if (name.Kind != HandleKind.TypeReference) continue;
            var tr = reader.GetTypeReference((TypeReferenceHandle)name);
            if (reader.GetString(tr.Name) == "CompilerGeneratedAttribute") return true;
        }
        return false;
    }

    private static SortedSet<string> Surface(string path)
    {
        using var fs = File.OpenRead(path);
        using var pe = new PEReader(fs);
        var reader = pe.GetMetadataReader();
        var provider = new TypeNameProvider();
        var lines = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var th in reader.TypeDefinitions)
        {
            var td = reader.GetTypeDefinition(th);
            var name = reader.GetString(td.Name);
            if (name == "<Module>" || name.StartsWith('<') || name.Contains("DisplayClass"))
                continue;
            // Emitted by the WPF markup compiler as needed; carries no API.
            if (name == "GeneratedInternalTypeHelper")
                continue;
            var ns = reader.GetString(td.Namespace);
            var full = (ns.Length == 0 ? "" : ns + ".") + name;

            lines.Add($"T {full}");

            foreach (var fh in td.GetFields())
            {
                var f = reader.GetFieldDefinition(fh);
                if (!Visible(f.Attributes)) continue;
                var type = f.DecodeSignature(provider, null);
                lines.Add($"F {full}.{reader.GetString(f.Name)} : {type}");
            }

            foreach (var mh in td.GetMethods())
            {
                var m = reader.GetMethodDefinition(mh);
                if (!Visible(m.Attributes)) continue;
                var sig = m.DecodeSignature(provider, null);
                var parms = string.Join(", ", sig.ParameterTypes);
                lines.Add($"M {full}.{reader.GetString(m.Name)}({parms}) : {sig.ReturnType}");
            }

            foreach (var ph in td.GetProperties())
            {
                var p = reader.GetPropertyDefinition(ph);
                var sig = p.DecodeSignature(provider, null);
                lines.Add($"P {full}.{reader.GetString(p.Name)} : {sig.ReturnType}");
            }

            foreach (var eh in td.GetEvents())
            {
                var e = reader.GetEventDefinition(eh);
                lines.Add($"E {full}.{reader.GetString(e.Name)} : {e.Type}");
            }
        }

        return lines;
    }

    private static void Main(string[] args)
    {
        if (args.Length != 2)
        {
            Console.Error.WriteLine("usage: apicheck <shipped.dll> <rebuilt.dll>");
            Environment.Exit(2);
        }

        var expected = Surface(args[0]);
        var actual = Surface(args[1]);

        var missing = expected.Except(actual).ToList();
        var added = actual.Except(expected).ToList();

        foreach (var line in missing) Console.WriteLine("- " + line);
        foreach (var line in added) Console.WriteLine("+ " + line);

        Console.Error.WriteLine(
            $"{expected.Count} expected members, {actual.Count} rebuilt, " +
            $"{missing.Count} missing, {added.Count} added");
        Environment.Exit(missing.Count == 0 ? 0 : 1);
    }
}
