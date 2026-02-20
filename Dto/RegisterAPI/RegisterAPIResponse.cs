using ResqResAPITests.Validators.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ResqResAPITests.Dto.RegisterAPI
{
    public class RegisterAPIResponse
    {
        public HttpStatusCode statusCode { get; set; }
        public required string rawJson { get; init; }
        public string? id { get; init; }
        public string? token { get; init; }
        public string? error { get; set; }
        public string? message { get; set; }
    }
}
