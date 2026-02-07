using Microsoft.IdentityModel.Tokens;
using Snack.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Snack.Helpers
{
	public class JwtLogin
	{
		private readonly string _secureKey;

		public JwtLogin(IConfiguration configuration)
		{
			_secureKey = configuration["JwtSettings:SecretKey"];
		}

		public string Generate(int adminId, string prenom, string nom)
		{
			var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secureKey));
			var credentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature);
			var header = new JwtHeader(credentials);

			var payload = new JwtPayload(
				issuer: adminId.ToString(),
				audience: null,
				claims: new List<Claim>
				{
					new Claim("prenom", prenom),  // Ajouter le prénom
					new Claim("nom", nom)         // Ajouter le nom
				},
				notBefore: DateTime.UtcNow,
				expires: DateTime.UtcNow.AddDays(1)
			);

			var securityToken = new JwtSecurityToken(header, payload);
			return new JwtSecurityTokenHandler().WriteToken(securityToken);
		}

		public JwtSecurityToken Verify(string jwt)
		{
			try
			{
				var tokenHandler = new JwtSecurityTokenHandler();
				var key = Encoding.ASCII.GetBytes(_secureKey);

				var validationParameters = new TokenValidationParameters
				{
					IssuerSigningKey = new SymmetricSecurityKey(key),
					ValidateIssuerSigningKey = true,
					ValidateIssuer = false,
					ValidateAudience = false,
					ClockSkew = TimeSpan.Zero
				};

				tokenHandler.ValidateToken(jwt, validationParameters, out SecurityToken validatedToken);

				return (JwtSecurityToken)validatedToken;
			}
			catch
			{
				throw new Exception("Signature du jeton invalide");
			}
		}
		public string GeneratePasswordResetToken(Admin user)
		{
			var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secureKey));
			var credentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature);
			var header = new JwtHeader(credentials);

			var payload = new JwtPayload(
				issuer: user.IdAdmin.ToString(),
				audience: null,
				claims: new List<Claim>
				{
			new Claim("email", user.Login),
			new Claim("action", "password-reset")
				},
				notBefore: DateTime.UtcNow,
				expires: DateTime.UtcNow.AddMinutes(30)
			);

			var token = new JwtSecurityToken(header, payload);
			return new JwtSecurityTokenHandler().WriteToken(token);
		}

	}

}
