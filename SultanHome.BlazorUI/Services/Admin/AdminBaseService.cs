using SultanHome.BlazorUI.Tools;
using System.Net.Http.Headers;

namespace SultanHome.BlazorUI.Services.Admin
{
    public class AdminBaseService
    {
        internal readonly HttpClient HttpClient;

        public AdminBaseService(IHttpClientFactory factory)
        {
            HttpClient = factory.CreateClient("api");
            HttpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthState.Token);
        }
    }
}
