namespace Baked.Test.Tools;

public abstract class ToolsSpec : ArchitectureSpec
{
    public static string TempFolder { get; } = Path.Join(AppContext.BaseDirectory, ".temp");

    public override void SetUp()
    {
        base.SetUp();

        Directory.CreateDirectory(TempFolder);
    }

    public override void TearDown()
    {
        base.TearDown();

        Directory.Delete(TempFolder, recursive: true);
    }
}