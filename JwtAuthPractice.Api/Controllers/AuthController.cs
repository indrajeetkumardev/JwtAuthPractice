using JwtAuthPractice.Business.Interfaces;
using JwtAuthPractice.Dto.AuthDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace JwtAuthPractice.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Create New User")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var user = await _authService.Register(registerDto);
            if(user == null)
            {
                return BadRequest();
            }
            return Ok("User Created");
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var token = await _authService.Login(loginDto);

            if(token == null)
            {
                return Unauthorized();
            }
            return Ok(token);
        }
    }
}
