using Baked;
using Baked.Tools.Commands;

Bake.New
    .WithoutBanner()
    .Application(app =>
    {
        app.Layers.AddCommandLine();

        app.Features.AddBindings(c => c.Command(types: [typeof(Extract)]));
    })
    .Run();