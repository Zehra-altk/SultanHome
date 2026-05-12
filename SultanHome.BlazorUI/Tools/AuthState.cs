using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace SultanHome.BlazorUI.Tools
{
    public static class AuthState
    {
        public static string? Token { get; set; }

        public static void SetToken(string? token)
        {
            Token = token;
        }

        public static void ClearToken()
        {
            Token = null;
        }

        public static bool IsAuthenticated => !string.IsNullOrEmpty(Token);

        public static string GetClaimValue(string claimType)
        {
            if (string.IsNullOrEmpty(Token)) return "";
            var handler = new JwtSecurityTokenHandler();
            JwtSecurityToken jwt = handler.ReadJwtToken(Token);
            Claim? userNameClaim = jwt.Claims.FirstOrDefault(x => x.Type == claimType);
            if (userNameClaim != null) return userNameClaim.Value;
            return "";
        }

        public static string UserName
        {
            get
            {
                return GetClaimValue("UserName");
            }
        }

        public static string UserEmail
        {
            get
            {
                return GetClaimValue(ClaimsIdentity.DefaultNameClaimType);
            }
        }
    }
}
