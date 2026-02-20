using System.Net;

namespace ResqResAPITests.Dto.RegisterAPI
{
    public class RegisterTestData
    {
        public string Description { get; set; }
        public RegisterRequest Request { get; set; }
        public ExpectedResult Expected { get; set; }
    }

    public class ExpectedResult
    {
        public HttpStatusCode StatusCode { get; set; }
        public RegisterExpectedResponse Response { get; set; }
        public string Schema { get; set; }
    }
}
