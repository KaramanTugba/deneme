using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace hadiMamaAl.WebApi.Jwt
{
    public class JwtHelper
    {

        public static string GenerateJwtToken(JwtDto jwtin)
        {
           var secretkey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtin.SecretKey));
            
            var credential= new SigningCredentials (secretkey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(JwtClaimNames.Id , jwtin.Id.ToString()),
                new Claim(JwtClaimNames.FirstName , jwtin.FirstName),
                new Claim(JwtClaimNames.LastName , jwtin.LastName),
                new Claim(JwtClaimNames.Email , jwtin.Email),
                new Claim(JwtClaimNames.Role , jwtin.Role.ToString()),


                new Claim(ClaimTypes.Role ,  jwtin.Role.ToString())
            };


            var expireTime = DateTime.Now.AddMinutes(jwtin.ExpireMinutes);
            var tokenDescriptor = new JwtSecurityToken(jwtin.Issuer, jwtin.Audience, claims, null, expireTime, credential);

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
            return token;

        }


    }
}
