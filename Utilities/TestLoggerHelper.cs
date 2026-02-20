using System.Text.Json;

namespace ResqResAPITests.Utilities
{
    public static class TestLoggerHelper
    {
        private static readonly string _rootFolder = Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts");

        static TestLoggerHelper()
        {
            Directory.CreateDirectory(_rootFolder);
        }

        public static void SaveLogsOnFailure()
        {
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            if (outcome == NUnit.Framework.Interfaces.TestStatus.Passed)
                return;

            var testName = TestContext.CurrentContext.Test.Name;
            var safeName = string.Join("_", testName.Split(Path.GetInvalidFileNameChars()));

            var path = Path.Combine(_rootFolder, $"{safeName}_{DateTime.UtcNow.ToString("yyyyMMdd_HHmmssfff")}.txt");

            var data = new
            {
                Test = testName,
                Outcome = outcome.ToString(),
                Message = TestContext.CurrentContext.Result.Message,
                StackTrace = TestContext.CurrentContext.Result.StackTrace
            };

            File.WriteAllText(path, JsonSerializer.Serialize(data));

            TestContext.Progress.WriteLine($"[ARTIFACT]: Saved failure logs: {path}");
        }

    }
}
