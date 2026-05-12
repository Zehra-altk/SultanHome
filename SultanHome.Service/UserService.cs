using Microsoft.AspNet.Identity;
using Microsoft.IdentityModel.Tokens;
using SultanHome.DataAccess;
using SultanHome.Entity;
using SultanHome.Entity.Dto;
using SultanHome.Tools;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SultanHome.Service
{
    public class UserService : IService<User>
    {
        private static UserService _instance;

        public static UserService Instance
        {
            get
            {
                if (_instance is null)
                {
                    _instance = new UserService();
                }
                return _instance;
            }
        }

        public bool Delete(User entity)
        {
            throw new NotImplementedException();
        }

        public List<User> GetAll()
        {
            throw new NotImplementedException();
        }

        public User GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Insert(User entity)
        {
            //User'ın parolası hashlenerek(şifrelenerek) db'ey kayıt edilmeli.
            entity.Password = HashPassword(entity.Password);
            return UserRepository.Instance.Insert(entity);
        }

        public bool Update(User entity)
        {
            throw new NotImplementedException();
        }

        public UserLoginResponseDto Login(UserLoginDto loginDto)
        {
            if (string.IsNullOrEmpty(loginDto.Email) || string.IsNullOrEmpty(loginDto.Password))
            {
                throw new ArgumentException("Email alanı ve parola alanı boş geçilemez!");
            }

            User? user = UserRepository.Instance.GetByEmail(loginDto.Email);
            if (user is null)
            {
                throw new InvalidOperationException("Email veya parola hatalı!");
            }

            var hasher = new PasswordHasher();
            PasswordVerificationResult result = hasher.VerifyHashedPassword(user.Password, loginDto.Password);
            if (result == PasswordVerificationResult.Success)
            {
                //Session Management (Oturum yönetimi)
                //Sisteme giren her bir kullanıcının (kimliği belirli veya belirsiz) bir session'ı vardır. 
                //Bu session kullanıcının oturumunu diğer kullanıcıların oturumunda ayıran özelliktir.
                //Sistemde kimliği tanımlanan (yani kayıt olmuş) kullanıcının sisteme login olması sonrasında login olduğu bilgisini belirli süre boyunca sistemde taşıyacağız.
                //Bir kaç farklı yöntem var, bu yöntemlerden api mimarisinde en yaygın ve en çok kullanılan JWT ile brearer token doğrulama yöntemidir.
                //Token'a ne vericez?
                //Login yönteminin client'a geri döndüğü token nesnesi içinde kullanıcının kimliği ile ilgili bilgileri taşıyacak şekilde hazırlanır. Bu bilgiler genellikle kullanıcının id'si, email adresi, rolü gibi bilgileri içerebilir.
                //Aynı zamanda bu token belirli bir süre boyunca geçerli olacak şekilde hazırlanır. Bu süre genellikle 15 dakika ile 1 saat arasında değişebilir, ancak uygulamanın ihtiyaçlarına göre daha uzun veya daha kısa olabilir.
                //Token nesnesi Microsoft.AspnetCore.Authentication.JwtBearer kütüphanesi ile oluşturulur.
                //Bu kütüphane ile token nesnesi belirli key'ler ile oluşturulduktan sonra endpointlere istek atılırken gönderilecek olan bu tokenın doğrulamasının yapılabilmesi için uygulamanın Program.cs dosyasında token mimarisinin hem kaydı hem de gerekli konfigürasyonları yapılması gerekir.
                string token = GenerateToken(user);
                return new UserLoginResponseDto()
                {
                    IsSuccess = true,
                    Token = token
                };
            }
            else
            {
                throw new InvalidOperationException("Email veya parola hatalı!");
            }
        }

        private string HashPassword(string password)
        {
            //Parola şifreleme yöntemleri çok fazla seçenek bulunmaktadır. Bu seçeneklerden hali hazırda kullanılabilecek yapılar bulunurken aynı zamanda bizlerde kendimiz şifreleme algoritmaları geliştirebiliriz.
            var hasher = new PasswordHasher();
            string hashedPassword = hasher.HashPassword(password);
            return hashedPassword;
        }

        /// <summary>
        /// Bu metot dışarıdan aldığı User parametresi içinde bulunan kullanıcı bilgilerine göre sistemde login olmayı sağlayan bir JWT bearer token nesnesi oluşturur.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private string GenerateToken(User user)
        {
            //Token oluşturma sırasında 3 tane parametre var. Bu parametrelerden en önemlisi ve jwt tokenı imzalayan tokenın benzersizliğini sağlayan ve kimsenin erişmemesi gereken secret keydir. Bu key genellikle uygulamanın configuration dosyasında veya direkt uygulama kodları arasında saklanır ve token oluşturulurken bu key kullanılarak token imzalanır.
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtInfo.SecurityKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddMinutes(60);

            //Token oluşturulurken tokenın içinde taşınacak olan bilgileri belirlemek için claim'ler kullanılır. Claim'ler tokenın içinde taşınacak olan key-value çiftleridir. Bu key-value çiftleri genellikle kullanıcının id'si, email adresi, rolü gibi bilgileri içerebilir.
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimsIdentity.DefaultNameClaimType, user.Email));
            claims.Add(new Claim("UserId", user.Id.ToString()));
            claims.Add(new Claim("UserName", user.Name));

            var token = new JwtSecurityToken(
                issuer: JwtInfo.Issuer,
                audience: JwtInfo.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
