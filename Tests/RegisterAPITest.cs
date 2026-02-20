using ResqResAPITests.Clients;
using ResqResAPITests.Dto.RegisterAPI;
using ResqResAPITests.Fixtures;
using ResqResAPITests.Utilities;
using ResqResAPITests.Validators;

namespace ResqResAPITests.Tests
{
    [TestFixture]
    public class RegisterAPITest: BaseTest
    {
        private RegisterClient _registerClient;
        private RegisterValidator _registerValidator;
        private RegisterFixture _registerFixture;
        private ApiResponse<RegisterAPIResponse>? _response;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            var provider = new EmbeddedJsonExpectedDataProvider<RegisterTestData>( "RegisterAPITests.json");
            _registerFixture = new RegisterFixture(provider);
            _registerValidator = new RegisterValidator(provider);
        }

        [SetUp]
        public void Setup()
        {
            InitTest();
            _registerClient = new RegisterClient(httpClient);
        }

        [Test]
        public async Task Register_ShouldReturnSuccess_WhenValidUser()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Valid_User");

            //Act
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Valid_User");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenMissingEmail()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Missing_Email");

            //Act
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Missing_Email");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenMissingPassword()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Missing_Password");

            //Act
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Missing_Password");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenInvalidEmailFormat()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Invalid_Email_Format");

            //Act
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Invalid_Email_Format");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenPasswordTooShort()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Invalid_Password_Too_Short");

            //Act
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Invalid_Password_Too_Short");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenPasswordIsNotAlphanumeric()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Invalid_Password_Not_Alphanumeric");

            //Act
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Invalid_Password_Not_Alphanumeric");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenEmailAlreadyRegistered()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Valid_User");
            await _registerClient.RegisterAsync(payload);

            //Act
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Invalid_Email_Already_Register");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenInvalidApiToken()
        {
            //Arrange
            var payload = _registerFixture.CreateRegisterPayload("Register_Invalid_Api_Token");

            //Act
            _registerClient.CleanHttpClientConfig();
            _response = await _registerClient.RegisterAsync(payload);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Invalid_Api_Token");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenEmptyPayload()
        {
            //Act
            _response = await _registerClient.RegisterAsync(new RegisterRequest());

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Invalid_Empty_Payload");
        }

        [Test]
        public async Task Register_ShouldThrow_WhenInvalidJsonPayload()
        {
            //Arrange
            var invalidJson = "{\n  \"string\"\n}";

            //Act
            _response = await _registerClient.RegisterAsync(invalidJson);

            //Assert
            _registerValidator.AssertUsingTestCase(_response, "Register_Invalid_Json_Payload");
        }

        [TearDown]
        public async Task CleanUp()
        {
            await CleanupTest(httpClient, _response.Data.id);
        }
    }
}