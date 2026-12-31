namespace Frigorino.Test.Infrastructure
{
    internal static class TestTempFolder
    {
        // Best effort: a leftover temp folder must not fail a passing test.
        public static void TryDelete(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path, recursive: true);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Could not delete {path}: {ex.Message}");
            }
        }
    }
}
