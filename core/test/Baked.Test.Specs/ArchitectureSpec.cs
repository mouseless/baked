using Baked.Testing;

namespace Baked.Test;

public abstract class ArchitectureSpec : Spec
{
    static ArchitectureSpec() =>
        Init(_ => { });

    int _realExitCode;

    public override void SetUp()
    {
        base.SetUp();

        _realExitCode = Environment.ExitCode;
    }

    public override void TearDown()
    {
        base.TearDown();

        MockMe.RestoreConsole();
        Environment.ExitCode = _realExitCode;
    }
}