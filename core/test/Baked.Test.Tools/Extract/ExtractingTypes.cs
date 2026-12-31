namespace Baked.Test.Tools.Extract;

public class ExtractingTypes : ToolsSpec
{
    [Test]
    public void Namespaces_are_nested()
    {
        var assembly = GiveMe.AnAssemblyFile("""
            namespace Shop
            {
                public class Order { }
            }

            namespace Shop.People
            {
                public class Customer { }
            }
        """);
        var app = GiveMe.AToolsApplication(args: $"extract --assembly {assembly}");
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldBeJson("""
        {
          "namespaces": [
            {
              "name": "Shop",
              "namespaces": [
                {
                  "name": "People",
                  "types": [
                    { "name": "Customer" }
                  ]
                }
              ],
              "types": [
                { "name": "Order" }
              ]
            }
          ]
        }
        """);
    }

    [Test]
    public void Type_from_another_assembly_is_printed_without_its_properties()
    {
        var assembly = GiveMe.AnAssemblyFile("""
            namespace Shop;

            public class Order { public System.Version Version { get; set; } }
        """);
        var app = GiveMe.AToolsApplication(args: $"extract --assembly {assembly}");
        var console = MockMe.TheConsole();

        app.Run();

        console.Out.ShouldBeJson("""
        {
          "namespaces": [
            {
              "name": "Shop",
              "types": [
                {
                  "name": "Order",
                  "properties": [
                    { "name": "Version", "propertyType": "System/Version" }
                  ]
                }
              ]
            },
            {
              "name": "System",
              "types": [
                { "name": "Version" }
              ]
            }
          ]
        }
        """);
    }
}