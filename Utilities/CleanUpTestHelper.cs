using System.Net;

namespace ResqResAPITests.Utilities
{
    public static class CleanUpTestHelper
    {
        public static async Task DeleteUserAsync(HttpClient httpClient, string userId)
        {
            if (string.IsNullOrEmpty(userId)) 
                return;

            //if id not null delete user
            var response = await httpClient.DeleteAsync($"/api/users/{userId}");
            if (response.StatusCode != HttpStatusCode.NoContent) throw new Exception("Error deleting user");
        }
    }
}
