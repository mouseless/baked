namespace Baked.Test.Tools.Extract;

public class ExtractingProperties : ToolsSpec
{
    [Test]
    public void Class_is_printed_with_its_properties()
    {
        var assembly = GiveMe.AnAssemblyFile("""
            namespace Shop;

            public class Order
            {
                public string Code { get; set; }
                public string Note { get; set; }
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
              "types": [
                {
                  "name": "Order",
                  "properties": [
                    { "name": "Code", "propertyType": "string" },
                    { "name": "Note", "propertyType": "string" }
                  ]
                }
              ]
            }
          ],
          "types": [
            { "name": "string" }
          ]
        }
        """);
    }

    [Test]
    public void Property_refers_to_its_type_by_path()
    {
        var assembly = GiveMe.AnAssemblyFile("""
            namespace Shop;

            public class Customer { }
            public class Order { public Customer Customer { get; set; } }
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
                { "name": "Customer" },
                {
                  "name": "Order",
                  "properties": [
                    { "name": "Customer", "propertyType": "Shop/Customer" }
                  ]
                }
              ]
            }
          ]
        }
        """);
    }
}