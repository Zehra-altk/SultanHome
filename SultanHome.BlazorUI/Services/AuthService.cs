using SultanHome.Entity.Dto;
using System.Threading.Tasks;

namespace SultanHome.BlazorUI.Services
{
    public class AuthService
    {
        private readonly HttpClient _client;

        public AuthService(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("api");
        }

        public async Task<UserLoginResponseDto> Login(UserLoginDto loginDto)
        {
            var response = await _client.PostAsJsonAsync<UserLoginDto>("auth/login", loginDto);
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                UserLoginResponseDto? responseDto = await response.Content.ReadFromJsonAsync<UserLoginResponseDto>();
                if (responseDto != null)
                {
                    //responseDto içindeki Token'ı kullanabiliriz.
                    return responseDto;
                }
            }
            return new UserLoginResponseDto()
            {
                IsSuccess = false,
                ErrorMessage = "Login sırasında bir hata oluştu!"
            };
        }
    }
}
