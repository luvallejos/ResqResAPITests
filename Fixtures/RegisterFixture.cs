using ResqResAPITests.Dto.RegisterAPI;
using ResqResAPITests.Utilities;

namespace ResqResAPITests.Fixtures
{
    public static class RegisterFixture
    {
        public static RegisterRequest CreateRegisterPayload(string testCase) 
        {
            //loading test data
            var registerTestDataFile = ResourcesHelper.GetEmbeddedResourceFromCommon("TestData", $"RegisterAPITests.json");
            var registerTestData = ResourcesHelper.DeserializeObject<Dictionary<string, RegisterTestData>>(registerTestDataFile);

            //create and return request
            return new RegisterRequest(registerTestData[testCase].Request.email, registerTestData[testCase].Request.password);
        } 
    }
}
