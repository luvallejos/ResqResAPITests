using System.Net;

namespace ResqResAPITests.Dto.RegisterAPI
{
    public class RegisterResponse
    {
        public HttpStatusCode statusCode { get; set; }
        public string id { get; set; }
        public string token { get; set; }
        public string error { get; set; }
        public string message { get; set; }
    }
}
