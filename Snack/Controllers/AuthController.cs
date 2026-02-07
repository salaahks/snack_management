using Microsoft.AspNetCore.Mvc;
using Snack.Repository;
using Snack.Models;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Snack.Helpers;
using NuGet.Common;
using Snack.DTO.Admin;
using Microsoft.AspNetCore.Authorization;
using Snack.DTO;
using System.Net;
using RestSharp;
using System.IdentityModel.Tokens.Jwt;

namespace Snack.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : Controller
	{
		private readonly IAuth _repository;
		private readonly JwtLogin _jwtLogin;

		public AuthController(IAuth repository, JwtLogin jwtLogin)
		{
			_repository = repository;
			_jwtLogin = jwtLogin;
		}

		[HttpPost("Inscription")]
		public IActionResult Inscription([FromBody] Snack.DTO.Admin.AdminDTO dto)
		{
			var admin = new Admin
			{
				Nom = dto.Nom,
				Prenom = dto.Prenom,
				Telephone = dto.Telephone,
				Login = dto.Login,
				Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
				ConfirmPassword = dto.ConfirmPassword,
			};
			return Created("success", _repository.Create(admin));
		}

		[HttpPost("login")]
		public IActionResult Login(LoginDTO dto)
		{
			var admin = _repository.GetByEmail(dto.Login);
			if (admin == null)
			{
				return Unauthorized(new AuthResponseDto
				{
					IsSuccess = false,
					Message = "Le login ou mot de passe incorrect",
				});
			}
			if (!BCrypt.Net.BCrypt.Verify(dto.Password, admin.Password))
			{
				return Unauthorized(new { message = "Login ou mot de passe incorrect" });
			}

			var jwt = _jwtLogin.Generate(admin.IdAdmin, admin.Prenom, admin.Nom);

			// Ajouter le JWT dans un cookie
			Response.Cookies.Append("jwt", jwt, new CookieOptions
			{
				HttpOnly = true,  // Empêche l'accès JavaScript au cookie
				Secure = false,   // Mettre à true si vous utilisez HTTPS
				Expires = DateTime.UtcNow.AddDays(1) // Définit la durée d'expiration du cookie
			});

			return Ok(new AuthResponseDto
			{
				Token = jwt,
				IsSuccess = true,
				Message = "Login Success."
			});
		}


		[HttpGet("admin")]
		public IActionResult Admin()
		{
			try
			{
				var jwt = Request.Cookies["jwt"];
				if (string.IsNullOrEmpty(jwt))
				{
					return Unauthorized(new { message = "Aucun jeton trouvé" });
				}

				var token = _jwtLogin.Verify(jwt);
				if (token == null)
				{
					return Unauthorized(new { message = "Jeton invalide" });
				}

				int adminId = int.Parse(token.Issuer);
				var admin = _repository.GetById(adminId);

				if (admin == null)
				{
					return NotFound(new { message = "Admin non trouvé" });
				}

				return Ok(admin);
			}
			catch (Exception ex)
			{
				return Unauthorized(new { message = ex.Message });
			}
		}

		[AllowAnonymous]
		[HttpPost("forgot-password")]
		public async Task<ActionResult> ForgetPassword(ForgetPasswordDTO forgetPasswordDTO)
		{
			var user = _repository.GetByEmail(forgetPasswordDTO.Login);
			if (user == null)
			{
				return Ok(new AuthResponseDto
				{
					IsSuccess = false,
					Message = "l'utilisateur n'existe pas avec cet e-mail"
				});
			}
			var token = _jwtLogin.GeneratePasswordResetToken(user);
			var resetLink = $"http://localhost:4200/reset-password?login={user.Login}&token={WebUtility.UrlEncode(token)}";

			/*using RestSharp;

			using RestSharp;

var client = new RestClient("https://send.api.mailtrap.io/api/send");
var request = new RestRequest();
request.AddHeader("Authorization", "Bearer c6145274a4f78d8d211ce314e0e45188");
request.AddHeader("Content-Type", "application/json");
request.AddParameter("application/json", "{\"from\":{\"email\":\"hello@demomailtrap.co\",\"name\":\"Mailtrap Test\"},\"to\":[{\"email\":\"club.teens02@gmail.com\"}],\"template_uuid\":\"acbd3181-e0f6-4e23-ba18-999b108cc8d3\",\"template_variables\":{\"user_email\":\"Test_User_email\",\"pass_reset_link\":\"Test_Pass_reset_link\"}}", ParameterType.RequestBody);
var response = client.Post(request);
System.Console.WriteLine(response.Content);;*/

			var client = new RestClient("https://send.api.mailtrap.io/api/send");

			var request = new RestRequest
			{
				Method = Method.Post,
				RequestFormat = DataFormat.Json
			};
			request.AddHeader("Authorization", "Bearer c6145274a4f78d8d211ce314e0e45188");
			request.AddJsonBody(new
			{
				from = new { email = "hello@demomailtrap.co" },
				to = new[] { new { email = user.Login } },
				template_uuid = "acbd3181-e0f6-4e23-ba18-999b108cc8d3",
				template_variables = new
				{
					user_email = user.Login,
					pass_reset_link = resetLink
				}
			});


			var response = client.Execute(request);
			if (response.IsSuccessful)
			{
				return Ok(new AuthResponseDto
				{
					IsSuccess = true,
					Message = "Email envoyé avec un lien de réinitialisation du mot de passe. Veuillez vérifier votre e-mail"
				});
			}
			else
			{
				return BadRequest(new AuthResponseDto
				{
					IsSuccess = false,
					Message = "échec de l'envoie e-mail"
				});
			}
		}

		[AllowAnonymous]
		[HttpPost("reset-password")]
		public IActionResult ResetPassword([FromBody] ResetPasswordDto dto)
		{
			var user = _repository.GetByEmail(dto.Login);
			if (user == null)
				return BadRequest(new AuthResponseDto { IsSuccess = false, Message = "Utilisateur non trouvé." });

			JwtSecurityToken jwtToken;
			try
			{
				jwtToken = _jwtLogin.Verify(dto.Token);
			}
			catch
			{
				return BadRequest(new AuthResponseDto { IsSuccess = false, Message = "Jeton invalide ou expiré." });
			}

			if (jwtToken.Issuer != user.IdAdmin.ToString()
				|| !jwtToken.Claims.Any(c => c.Type == "action" && c.Value == "password-reset"))
			{
				return BadRequest(new AuthResponseDto { IsSuccess = false, Message = "Jeton non autorisé." });
			}

			user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
			_repository.Update(user);  

			return Ok(new AuthResponseDto { IsSuccess = true, Message = "Mot de passe réinitialisé avec succès." });
		}


	}
}