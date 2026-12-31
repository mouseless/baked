using Baked.Architecture;
using Baked.Testing;
using System.CommandLine;
using System.CommandLine.Parsing;

namespace Baked.Test;

public static class CommandLineExtensions
{
    extension(Stubber giveMe)
    {
        public Application ACommandLineApplication(
            string? args = default,
            Command[]? commands = default,
            IFeature[]? features = default
        )
        {
            args ??= string.Empty;
            commands ??= [];
            features ??= [];

            var commandFeatures = commands.Select(giveMe.Spec.MockMe.ACommandFeature);

            return giveMe.ABake().Application(app =>
            {
                app.Layers.AddCommandLine(args: [.. CommandLineParser.SplitCommandLine(args)]);
                app.Features.AddRange(commandFeatures);
                app.Features.AddRange(features);
            });
        }

        public Command ACommand(
            string? name = default,
            string? description = default,
            string? option = default,
            Action<string?>? onRun = default,
            int exitCode = 0
        )
        {
            name ??= "test-command";
            option ??= "--test-option";

            var optionOfCommand = new Option<string>(option);
            var result = new Command(name, description) { optionOfCommand };
            result.SetAction(parseResult =>
            {
                onRun?.Invoke(parseResult.GetValue(optionOfCommand));

                return exitCode;
            });

            return result;
        }
    }

    extension(Mocker mockMe)
    {
        public IFeature ACommandFeature(Command command) =>
            mockMe.AFeature(configure: configurator =>
                configurator.CommandLine.ConfigureCommandCollection(commands => commands.Add(command))
            );
    }
}