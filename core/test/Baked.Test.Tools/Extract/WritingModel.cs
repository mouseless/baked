namespace Baked.Test.Tools.Extract;

public class WritingModel : ToolsSpec
{
    [Test]
    public void When_out_is_given__model_is_written_to_that_file()
    {
        var assembly = GiveMe.AnAssemblyFile("public class Order { }");
        var @out = Path.Join(TempFolder, "model.json");
        var app = GiveMe.AToolsApplication(args: $"extract --assembly {assembly} --out {@out}");
        var console = MockMe.TheConsole();

        app.Run();

        File.ReadAllText(@out).ShouldBeJson("""{ "types": [{ "name": "Order" }] }""");
        console.Out.ShouldBeEmpty();
    }
}