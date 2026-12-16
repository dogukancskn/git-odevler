using HelpDeskApi.Data;
using HelpDeskApi.Models;
using HelpDeskApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        JwtTokenService jwtTokenService
        ) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FullName = request.FullName
            };

            IdentityResult result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                if (result.Errors.Any(e =>
                e.Code == "DuplicateUserName"))
                {
                    return Conflict(new
                    {
                        message = "Bu e-posta adresi zaten kayıtlı."
                    });
                }

                return BadRequest(new
                {
                    errors = result.Errors.Select(e => new
                    {
                        e.Code,
                        e.Description
                    })
                });
            }

            var roleResult = await userManager.AddToRoleAsync(user, Roles.Customer);

            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(user);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "Kullanıcı rolü atanamadı"
                    }
                );
            }

            return StatusCode(
                StatusCodes.Status201Created,
                new
                {
                    id = user.Id,
                    email = user.Email
                }
            );
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                return Unauthorized(new
                {
                    message = "E-posta veya parola hatalı."
                });
            }

            var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    message = "E-posta veya parola hatalı."
                });
            }

            var tokenResult = await jwtTokenService.CreateAsync(user);

            return Ok(new
            {
                accessToken = tokenResult.AccessToken,
                expiresAtUtc = tokenResult.ExpiresAtUtc
            });

        }
    }
}
