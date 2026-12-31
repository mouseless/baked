using Baked.Tools.Commands;

using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace Baked.Test.Tools.Binding;

public class BindingCommands : ToolsSpec
{
    [Description("Greets people")]
    public class GreetPeople : ICommand
    {
        [Description("Person to greet")]
        public required string[] Name { get; init; }

        [Description("Mark to end with")]
        public string EndMark { get; init; } = ".";

        public void Execute() =>
            Console.Write($"Hello {string.Join(" and ", Name)}{EndMark}");
    }

    [Test]
    public void Command_takes_its_name_and_description_from_its_class()
    {
        var app = GiveMe.AToolsApplication(args: "--help", commands: [typeof(GreetPeople)]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldMatch(@"greet-people\s+Greets people");
    }

    [TestCase(@"--name <name> \(REQUIRED\)\s+Person to greet")]
    [TestCase(@"--end-mark <end-mark>\s+Mark to end with")]
    public void Options_take_their_names_and_descriptions_from_properties(string expected)
    {
        var app = GiveMe.AToolsApplication(args: "greet-people --help", commands: [typeof(GreetPeople)]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldMatch(expected);
    }

    [TestCase("greet-people --name Ada --end-mark !", "Hello Ada!")]
    [TestCase("greet-people --name Ada --name Alan --end-mark !", "Hello Ada and Alan!")]
    [TestCase("greet-people --name Ada", "Hello Ada.")]
    public void Command_is_executed_with_given_options(string args, string expected)
    {
        var app = GiveMe.AToolsApplication(args: args, commands: [typeof(GreetPeople)]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldBe(expected);
    }

    [Test]
    public void When_a_required_option_is_not_given__error_is_printed()
    {
        var app = GiveMe.AToolsApplication(args: "greet-people", commands: [typeof(GreetPeople)]);
        var console = MockMe.TheConsole();

        app.Run();

        console.Error.ShouldContain("Option '--name' is required");
        Environment.ExitCode.ShouldBe(1);
    }
}