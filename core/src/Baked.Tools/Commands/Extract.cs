using System.ComponentModel;
using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Baked.Tools.Commands;

[Description("Extracts the domain model as JSON")]
public class Extract : ICommand
{
    static readonly JsonSerializerOptions _json = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true
    };

    [Description("Domain assembly to read, can be repeated")]
    public required string[] Assembly { get; init; }

    [Description("File to write to, instead of the console")]
    public string? Out { get; init; }

    public void Execute()
    {
        using var context = new MetadataLoadContext(new PathAssemblyResolver(GetAssemblyPaths()));

        var domainTypes = Assembly
            .SelectMany(path => context.LoadFromAssemblyPath(Path.GetFullPath(path)).GetExportedTypes())
            .ToHashSet();
        var propertyTypes = domainTypes
            .SelectMany(type => type.GetProperties())
            .Select(property => property.PropertyType)
            .Where(type => !type.ContainsGenericParameters);
        var types = domainTypes
            .Union(propertyTypes)
            .Select(type => (@namespace: NamespaceOf(type), json: BuildType(type, withMembers: domainTypes.Contains(type))))
            .OrderBy(type => $"{type.json["name"]}", StringComparer.Ordinal)
            .ToList();

        var model = BuildNamespace(null, types, depth: 0).ToJsonString(_json);

        if (Out is null)
        {
            Console.WriteLine(model);
        }
        else
        {
            File.WriteAllText(Out, model);
        }
    }

    IEnumerable<string> GetAssemblyPaths()
    {
        var folders = Assembly.Select(path => Path.GetDirectoryName(Path.GetFullPath(path)) ?? string.Empty).Distinct();
        var runtime = $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}".Split(Path.PathSeparator);

        return folders
            .SelectMany(folder => Directory.GetFiles(folder, "*.dll"))
            .Concat(runtime)
            .DistinctBy(Path.GetFileName);
    }

    static JsonObject BuildNamespace(string? name, List<(string[] @namespace, JsonObject json)> types, int depth)
    {
        var namespaces = types
            .Where(type => type.@namespace.Length > depth)
            .GroupBy(type => type.@namespace[depth])
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => BuildNamespace(group.Key, [.. group], depth + 1));

        var result = new JsonObject();
        if (name is not null) { result["name"] = name; }

        AddArray(result, "namespaces", namespaces);
        AddArray(result, "types", types.Where(type => type.@namespace.Length == depth).Select(type => type.json));

        return result;
    }

    static JsonObject BuildType(Type type, bool withMembers)
    {
        var result = new JsonObject { ["name"] = NameOf(type) };
        if (withMembers)
        {
            AddArray(result, "properties", type.GetProperties().Select(BuildProperty));
        }

        return result;
    }

    static JsonObject BuildProperty(PropertyInfo property) =>
        new()
        {
            ["name"] = property.Name,
            ["propertyType"] = string.Join('/', [.. NamespaceOf(property.PropertyType), NameOf(property.PropertyType)])
        };

    static void AddArray(JsonObject parent, string name, IEnumerable<JsonObject> items)
    {
        var array = new JsonArray([.. items]);
        if (array.Count == 0) { return; }

        parent[name] = array;
    }

    static string[] NamespaceOf(Type type) =>
        type.Namespace is not null && type.GetCSharpFriendlyFullName().StartsWith($"{type.Namespace}.")
            ? type.Namespace.Split('.')
            : [];

    static string NameOf(Type type) =>
        type.GetCSharpFriendlyFullName()[NamespaceOf(type).Sum(part => part.Length + 1)..];
}