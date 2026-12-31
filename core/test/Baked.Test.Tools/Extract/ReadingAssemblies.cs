namespace Baked.Test.Tools.Extract;

public class ReadingAssemblies : ToolsSpec
{
    [Test]
    public void Assemblies_are_printed_together()
    {
        var orders = GiveMe.AnAssemblyFile("namespace Shop; public class Order { }", name: "Orders");
        var people = GiveMe.AnAssemblyFile("namespace Shop; public class Customer { }", name: "People");
        var app = GiveMe.AToolsApplication(args: $"extract --assembly {orders} --assembly {people}");
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldBeJson("""
        {
          "namespaces": [
            {
              "name": "Shop",
              "types": [
                { "name": "Customer" },
                { "name": "Order" }
              ]
            }
          ]
        }
        """);
    }

    [Test]
    public void Assembly_is_never_loaded()
    {
        var assembly = GiveMe.AnAssemblyFile("public class Order { }", name: "NeverLoaded");
        var app = GiveMe.AToolsApplication(args: $"extract --assembly {assembly}");
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldContain("Order");
        AppDomain.CurrentDomain.GetAssemblies().ShouldNotContain(a => a.GetName().Name == "NeverLoaded");
    }

    [Test]
    public void When_no_assembly_is_given__error_is_printed()
    {
        var app = GiveMe.AToolsApplication(args: "extract");
        var console = MockMe.TheConsole();

        app.Run();

        console.Error.ShouldContain("Option '--assembly' is required");
        Environment.ExitCode.ShouldBe(1);
    }

    [Test]
    public void When_assembly_does_not_exist__error_is_printed()
    {
        var app = GiveMe.AToolsApplication(args: "extract --assembly missing.dll");
        var console = MockMe.TheConsole();

        app.Run();

        console.Error.ShouldContain("missing.dll");
        Environment.ExitCode.ShouldBe(1);
    }
}