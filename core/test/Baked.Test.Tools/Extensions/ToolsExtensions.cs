using Baked.Architecture;
using Baked.Testing;

namespace Baked.Test.Tools;

public static class ToolsExtensions
{
    extension(Stubber giveMe)
    {
        public Application AToolsApplication(
            string? args = default,
            Type[]? commands = default
        )
        {
            commands ??= [typeof(Baked.Tools.Commands.Extract)];

            var binding = new BindingFeature.Configurator().Command(types: commands);

            return giveMe.ACommandLineApplication(args: args, features: [binding]);
        }
    }
}