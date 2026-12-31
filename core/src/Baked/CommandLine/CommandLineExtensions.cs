using Baked.Architecture;
using Baked.CommandLine;
using System.CommandLine;

namespace Baked;

public static class CommandLineExtensions
{
    public class Configurator(LayerConfigurator _configurator)
    {
        public void ConfigureCommandCollection(Action<ICommandCollection> configuration) =>
            _configurator.Configure(configuration);

        public void ConfigureRootCommand(Action<RootCommand> configuration) =>
            _configurator.Configure(configuration);
    }

    extension(LayerConfigurator configurator)
    {
        public Configurator CommandLine => new(configurator);
    }

    extension(List<ILayer> layers)
    {
        public void AddCommandLine(
            string[]? args = default
        ) => layers.Add(new CommandLineLayer(args ?? Environment.GetCommandLineArgs()[1..]));
    }
}