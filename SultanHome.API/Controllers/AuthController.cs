using Microsoft.AspNetCore.Mvc;
using SultanHome.Entity;
using SultanHome.Entity.Dto;
using SultanHome.Service;

namespace SultanHome.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public UserLoginResponseDto Login(UserLoginDto loginDto)
        {
            return UserService.Instance.Login(loginDto);
        }

        [HttpPost("register")]
        public UserRegisterResponseDto Register(User entity)
        {
            if (string.IsNullOrEmpty(entity.Name) || string.IsNullOrEmpty(entity.Email) || string.IsNullOrEmpty(entity.Password))
            {
                throw new ArgumentException("Name, Email and Password are required.");
            }

            bool sonuc = UserService.Instance.Insert(entity);
          
            return new UserRegisterResponseDto
            {
                IsSuccess = sonuc,
                ErrorMessage = sonuc ? "İşlem başarılı" : "Kayıt olma işlemi sırasında bir hata oluştu! Lütfen tekrar deneyiniz."
            };
        }
    }
}
