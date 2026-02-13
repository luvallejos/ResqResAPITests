
namespace ResqResAPITests.Infrastructure
{
    public class TestEnvironment
    {
        #region Properties
        public Uri BaseUrl { get; set; }
        public string ApiKey { get; set; }
        #endregion

        #region Constructor
        public TestEnvironment(string baseUrl, string apiKey)
        {
            BaseUrl = new Uri(baseUrl);
            ApiKey = apiKey;
        }
        #endregion
    }
}
