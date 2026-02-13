using ResqResAPITests.Dto;
using ResqResAPITests.Infrastructure;
using ResqResAPITests.Utilities;

namespace ResqResAPITests.Tests
{
    public abstract class BaseTest
    {
        #region Properties
        public HttpClient httpClient { get; set; }
        public TestEnvironment TestEnvironment { get; set; }
        #endregion

        #region Methods

        public void InitTest() 
        {
            SetEnvironmentVariables();

            SetHttpClient();
        }

        public void SetEnvironmentVariables()
        {
            //getting target environment from pipeline or local config
            var targetEnv = Environment.GetEnvironmentVariable("TARGET_ENV") ?? "local";
            TestContext.Progress.WriteLine($"[RUNNING TEST]: {TestContext.CurrentContext.Test.Name}");

            var envDataFile = ResourcesHelper.GetEmbeddedResourceFromCommon("Config", $"{targetEnv}.json");
            var envData = ResourcesHelper.DeserializeObject<EnvironmentData>(envDataFile);

            TestEnvironment = new TestEnvironment(envData.BaseUrl, envData.ApiKey);
        }

        public void SetHttpClient() 
        {
            httpClient = new HttpClient { BaseAddress = TestEnvironment.BaseUrl };
            httpClient.DefaultRequestHeaders.Add("x-api-key", TestEnvironment.ApiKey);
        }

        public async Task CleanupTest(HttpClient httpClient, string id)
        {
            //delete user if id is not null
            await CleanUpTestHelper.DeleteUserAsync(httpClient, id);

            //save logs if test fails
            TestLoggerHelper.SaveLogsOnFailure();
        }

        #endregion
    }
}
