using System.Text.Json;
using System.Text.Json.Nodes;

namespace Baked.Test.Tools;

public static class JsonExtensions
{
    static readonly JsonSerializerOptions _indented = new() { WriteIndented = true };

    static string? Indent(string json) =>
        JsonNode.Parse(json)?.ToJsonString(_indented);

    extension(string actual)
    {
        public void ShouldBeJson(string expected)
        {
            actual.ShouldNotBeEmpty();

            Indent(actual).ShouldBe(Indent(expected));
        }
    }
}