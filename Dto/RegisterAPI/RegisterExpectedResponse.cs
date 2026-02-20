using ResqResAPITests.Validators.Common;
using System.Net;

namespace ResqResAPITests.Dto.RegisterAPI
{
    public class RegisterExpectedResponse
    {
        public HttpStatusCode statusCode { get; set; }
        public FieldRule Id { get; set; }
        public FieldRule Token { get; set; }
        public FieldRule Error { get; set; }
        public FieldRule Message { get; set; }
    }
}
