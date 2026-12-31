using Baked.Testing;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Baked.Test.Tools;

public static class AssemblyExtensions
{
    extension(Stubber _)
    {
        public string AnAssemblyFile(string code,
            string? name = default
        )
        {
            name ??= "Domain";

            var result = Path.Join(ToolsSpec.TempFolder, $"{name}.dll");
            var compilation = CSharpCompilation.Create(name,
                syntaxTrees: [CSharpSyntaxTree.ParseText(code)],
                references: [MetadataReference.CreateFromFile(typeof(object).Assembly.Location)],
                options: new(OutputKind.DynamicallyLinkedLibrary)
            );

            compilation.Emit(result).Diagnostics.ShouldBeEmpty();

            return result;
        }
    }
}