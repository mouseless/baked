namespace Baked.Test.CommandLine;

public class RunningCommands : ArchitectureSpec
{
    [Test]
    public void Given_command_runs_with_its_options()
    {
        var actual = string.Empty;
        var greet = GiveMe.ACommand(
            name: "greet",
            option: "--name",
            onRun: name => actual = name
        );
        var app = GiveMe.ACommandLineApplication(args: "greet --name baked", commands: [greet]);

        app.Run();

        actual.ShouldBe("baked");
    }

    [TestCase(0)]
    [TestCase(3)]
    public void Exit_code_is_what_command_returns(int exitCode)
    {
        var exit = GiveMe.ACommand(name: "exit", exitCode: exitCode);
        var app = GiveMe.ACommandLineApplication(args: "exit", commands: [exit]);
        Environment.ExitCode = 1;

        app.Run();

        Environment.ExitCode.ShouldBe(exitCode);
    }

    [Test]
    public void When_command_throws__error_is_printed_and_exit_code_is_one()
    {
        var @throw = GiveMe.ACommand(name: "throw", onRun: _ => throw new("test error"));
        var app = GiveMe.ACommandLineApplication(args: "throw", commands: [@throw]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Error.ShouldContain("test error");
        Environment.ExitCode.ShouldBe(1);
    }

    [Test]
    public void When_command_is_unknown__error_is_printed_and_exit_code_is_one()
    {
        var greet = GiveMe.ACommand(name: "greet");
        var app = GiveMe.ACommandLineApplication(args: "gret", commands: [greet]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Error.ShouldContain("'gret'");
        Environment.ExitCode.ShouldBe(1);
    }

    [Test]
    public void Commands_are_collected_from_all_features()
    {
        var greet = GiveMe.ACommand(name: "greet", description: "Greets by name");
        var exit = GiveMe.ACommand(name: "exit", description: "Exits with code");
        var app = GiveMe.ACommandLineApplication(args: "--help", commands: [greet, exit]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldContain("Greets by name");
        console.Out.ShouldContain("Exits with code");
    }

    [Test]
    public void When_no_command_is_given__help_is_printed_and_exit_code_is_one()
    {
        var greet = GiveMe.ACommand(name: "greet", description: "Greets by name");
        var app = GiveMe.ACommandLineApplication(commands: [greet]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldContain("Greets by name");
        Environment.ExitCode.ShouldBe(1);
    }

    [TestCase("", "root ran")]
    [TestCase("--help", "Description of root")]
    [TestCase("greet", "greet ran")]
    public void Features_can_configure_root_command(string args, string expected)
    {
        var greet = GiveMe.ACommand(name: "greet", onRun: _ => Console.WriteLine("greet ran"));
        var feature = MockMe.AFeature(configure: configurator =>
            configurator.CommandLine.ConfigureRootCommand(root =>
            {
                root.Description = "Description of root";
                root.SetAction(_ => Console.WriteLine("root ran"));
            })
        );
        var app = GiveMe.ACommandLineApplication(
            args: args,
            commands: [greet],
            features: [feature]
        );
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldContain(expected);
        Environment.ExitCode.ShouldBe(0);
    }
}