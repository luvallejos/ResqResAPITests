using ResqResAPITests.Dto.RegisterAPI;
using ResqResAPITests.Utilities;

namespace ResqResAPITests.Fixtures
{
    public class RegisterFixture
    {
        #region Variables
        private readonly IExpectedDataProvider<RegisterTestData> _dataProvider;
        #endregion

        #region Constructor
        public RegisterFixture(IExpectedDataProvider<RegisterTestData> dataProvider)
        {
            _dataProvider = dataProvider;
        }
        #endregion

        public RegisterRequest CreateRegisterPayload(string testCase) 
        {
            //loading test data
            var registerExpectedData = _dataProvider.Get(testCase);

            //create and return request
            return new RegisterRequest(registerExpectedData.Request.email, registerExpectedData.Request.password);
        } 
    }
}
