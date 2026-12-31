# Command Line

This layer turns an application into a command line tool. Baked uses .NET's
`System.CommandLine` library for parsing the arguments and printing the help.

```csharp
app.Layers.AddCommandLine();
```

## Configuration Targets

`CommandLine` layer provides `ICommandCollection` and `RootCommand` as
configuration targets.

### `ICommandCollection`

This target is provided in `Run` phase. To configure it in a feature;

```csharp
configurator.CommandLine.ConfigureCommandCollection(commands =>
{
    ...
});
```

### `RootCommand`

This target is provided in `Run` phase. It holds all the commands, and is what
runs when no command is given. To configure it in a feature;

```csharp
configurator.CommandLine.ConfigureRootCommand(root =>
{
    ...
});
```

## Phases

This layer introduces following `Start` phases to the application it is added;

- `Run`: This phase runs at the latest stage. After all features are applied, it
  adds the commands to the root command, runs the one given in the arguments and
  sets the exit code of the process
