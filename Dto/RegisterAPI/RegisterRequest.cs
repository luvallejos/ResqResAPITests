namespace ResqResAPITests.Dto.RegisterAPI
{
    public class RegisterRequest
    {
        public string email { get; set; }
        public string password { get; set; }

        public RegisterRequest()
        {

        }

        public RegisterRequest(string email, string password)
        {
            this.email = email;
            this.password = password;
        }
    }
}