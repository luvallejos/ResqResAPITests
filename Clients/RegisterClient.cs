using Newtonsoft.Json;
using ResqResAPITests.Dto.RegisterAPI;
using System.Text;

namespace ResqResAPITests.Clients
{
    public class RegisterClient
    {
        #region Variables
        private HttpClient _httpClient;
        #endregion

        #region Constructor
        public RegisterClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        #endregion

        #region Methods
        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request) 
        {
            //building the request
            var body = System.Text.Json.JsonSerializer.Serialize(request);
            TestContext.Progress.WriteLine($"[PAYLOAD]: {body}");

            var payload = new StringContent(body, Encoding.UTF8, "application/json");

            //sending request
            return await ExecutePostAsync(payload);
        }

        public async Task<RegisterResponse> RegisterAsync(string rawJson)
        {
            TestContext.Progress.WriteLine($"[PAYLOAD]: {rawJson}");
            var payload = new StringContent(rawJson, Encoding.UTF8, "application/json");

            //sending request
            return await ExecutePostAsync(payload);
        }

        private async Task<RegisterResponse> ExecutePostAsync(StringContent payload) 
        {
            //sending the request
            TestContext.Progress.WriteLine($"[REQUEST]: POST /api/register");
            var response = await _httpClient.PostAsync($"/api/register", payload);

            //getting and parsing response
            var json = await response.Content.ReadAsStringAsync();
            TestContext.Progress.WriteLine($"[JSON RESPONSE]: {json}");

            var responseObject = JsonConvert.DeserializeObject<RegisterResponse>(json);
            responseObject.statusCode = response.StatusCode;


            return responseObject;
        }

        public void CleanHttpClientConfig()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("x-api-key", "");
        }
        #endregion

    }
}
