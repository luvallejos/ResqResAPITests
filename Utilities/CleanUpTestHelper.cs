using System.Net;

namespace ResqResAPITests.Utilities
{
    public static class CleanUpTestHelper
    {
        public static async Task DeleteUserAsync(HttpClient httpClient, string id)
        {
            if (string.IsNullOrEmpty(id)) 
                return;

            //if id not null delete user
            var response = await httpClient.DeleteAsync($"/api/users/{id}");
            if (response.StatusCode != HttpStatusCode.NoContent) throw new Exception("Error deleting user");
        }
    }
}
