using Frigorino.Test.Infrastructure;
using ImageMagick;

namespace Frigorino.IntegrationTests.Hooks;

[Binding]
public class TestRunHooks
{
    private static readonly string MagickTempRoot =
        Path.Combine(Path.GetTempPath(), "frigorino-it-magick-" + Guid.NewGuid().ToString("N"));

    [BeforeTestRun]
    public static async Task BeforeTestRun()
    {
        await PostgresFixture.Instance.StartAsync();
        await PlaywrightFixture.Instance.InitializeAsync();
        SpaBuildHelper.EnsureSpaIsBuilt();

        // Every host boot makes ImageMagick write its config files to a new temp folder that is never
        // removed (AddImageProcessing). Collect them under one folder that AfterTestRun deletes.
        Directory.CreateDirectory(MagickTempRoot);
        MagickNET.SetTempDirectory(MagickTempRoot);
    }

    [AfterTestRun]
    public static async Task AfterTestRun()
    {
        TestTempFolder.TryDelete(MagickTempRoot);
        await PlaywrightFixture.Instance.DisposeAsync();
        await PostgresFixture.Instance.DisposeAsync();
    }
}
