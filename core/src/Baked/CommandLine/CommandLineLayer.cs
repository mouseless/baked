using Baked.Architecture;
using System.CommandLine;

using static Baked.CommandLine.CommandLineLayer;

namespace Baked.CommandLine;

public class CommandLineLayer(string[] _args)
    : LayerBase<Run>
{
    readonly ICommandCollection _commands = new CommandCollection();
    readonly RootCommand _root = [];

    protected override PhaseContext GetContext(Run phase) =>
        phase.CreateContextBuilder()
            .Add(_commands)
            .Add(_root)
            .OnDispose(() =>
            {
                foreach (var command in _commands)
                {
                    _root.Add(command);
                }

                Environment.ExitCode = _root.Parse(_args).Invoke();
            })
            .Build();

    protected override IEnumerable<IPhase> GetStartPhases()
    {
        yield return new Run();
    }

    public class Run()
        : PhaseBase(PhaseOrder.Latest);
}