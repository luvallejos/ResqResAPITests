using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;
using ResqResAPITests.Dto.RegisterAPI;
using ResqResAPITests.Utilities;
using ResqResAPITests.Validators.Common;

namespace ResqResAPITests.Validators
{
    public class RegisterValidator : IResponseValidator<ApiResponse<RegisterAPIResponse>>
    {
        #region Variables
        private readonly IExpectedDataProvider<RegisterTestData> _dataProvider;

        private static readonly Dictionary<string, JSchema> _registerSchemas = new()
        {
            ["SuccessSchema"] = RegisterSchemas.Success,
            ["ValidationError400"] = RegisterSchemas.ValidationError400,
            ["Unauthorized401"] = RegisterSchemas.Unauthorized401
        };
        #endregion

        #region Constructor
        public RegisterValidator(IExpectedDataProvider<RegisterTestData> dataProvider)
        {
            _dataProvider = dataProvider;
        }
        #endregion

        #region Methods
        public void AssertUsingTestCase(ApiResponse<RegisterAPIResponse> actualResponse, string testCase) 
        {
            var expectedData = _dataProvider.Get(testCase);

            AssertActualResponseEqualsExpectedData(actualResponse, expectedData);
            AssertResponseSchema(actualResponse, expectedData);
        }

        private void AssertActualResponseEqualsExpectedData(ApiResponse<RegisterAPIResponse> response, RegisterTestData registerExpectedData)
        {
            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(registerExpectedData.Expected.StatusCode));

                FieldAsserts.Validate(nameof(response.Data.id), response.Data.id, registerExpectedData.Expected.Response.Id);
                FieldAsserts.Validate(nameof(response.Data.token), response.Data.token, registerExpectedData.Expected.Response.Token);
                FieldAsserts.Validate(nameof(response.Data.error), response.Data.error, registerExpectedData.Expected.Response.Error);
                FieldAsserts.Validate(nameof(response.Data.message), response.Data.message, registerExpectedData.Expected.Response.Message);
            });
        }

        private void AssertResponseSchema(ApiResponse<RegisterAPIResponse> response, RegisterTestData registerExpectedData) 
        {

           if (!_registerSchemas.TryGetValue(registerExpectedData.Expected.Schema, out var schema))
               throw new KeyNotFoundException($"Schema '{registerExpectedData.Expected.Schema}' no está registrado");

            var json = JObject.Parse(response.RawJson);
            bool isValid = json.IsValid(schema, out System.Collections.Generic.IList<string> errors);
            Assert.That(isValid, Is.True, "Schema does not match. Following errors found:\n- " + string.Join("\n- ", errors));
        }
        #endregion
    }
}
