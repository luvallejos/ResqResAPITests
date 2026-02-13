using ResqResAPITests.Dto.RegisterAPI;
using ResqResAPITests.Utilities;

namespace ResqResAPITests.Validators
{
    public static class RegisterValidator
    {
        #region Variables
        #endregion

        #region Methods
        public static void AssertResponse(RegisterResponse response, string testCase)
        {
            //loading expected test data
            var registerTestDataFile = ResourcesHelper.GetEmbeddedResourceFromCommon("TestData", $"RegisterAPITests.json");
            var registerExpectedData = ResourcesHelper.DeserializeObject<Dictionary<string, RegisterTestData>>(registerTestDataFile);

            Assert.Multiple(() =>
            {
                //Validate Status Code
                Assert.That(response.statusCode, Is.EqualTo(registerExpectedData[testCase].Expected.StatusCode));

                //Validate Response content
                ValidateResponseFields("id", response.id, registerExpectedData[testCase].Expected.Response.id);
                ValidateResponseFields("token", response.token, registerExpectedData[testCase].Expected.Response.token);
                ValidateResponseFields("error", response.error, registerExpectedData[testCase].Expected.Response.error);
                ValidateResponseFields("message", response.message, registerExpectedData[testCase].Expected.Response.message);
            });
        }

        private static void ValidateResponseFields(string fieldName, string responseValue, string expectedRuleOrValue)
        {
            switch (expectedRuleOrValue.ToLowerInvariant())
            {
                case "not_null":
                    Assert.False(string.IsNullOrWhiteSpace(responseValue), $"Field '{fieldName}' should not be null and found {responseValue}");
                    break;
                case "not_exist":
                    Assert.True(string.IsNullOrWhiteSpace(responseValue), $"Field '{fieldName}' should be null and found {responseValue}");
                    break;
                default:
                    Assert.That(responseValue, Is.EqualTo(expectedRuleOrValue), $"Field '{fieldName}' expected to be {expectedRuleOrValue} and found {expectedRuleOrValue}");
                    break;
            }
        }

        #endregion
    }
}
