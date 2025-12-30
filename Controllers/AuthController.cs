
using Microsoft.AspNetCore.Mvc;
using Ecomerce.DTOs.Auth;
using Ecomerce.Services;
using Ecomerce.Helper;
using Ecomerce.Services.Interfaces;
using Ecomerce.Exceptions;


namespace Ecomerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromBody] UserRegisterDto dto)
        {
             if (dto == null)
                throw new ValidationException("Body is null");

            if (!ModelState.IsValid)
             {
               throw new ValidationException("Complete Body is Required");
             }

            var response = await _authService.RegisterUserAsync(dto);
            
            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLogingDto dto)
        {
            var response = await _authService.LoginAsync(dto);

            return Ok(response);
        }
    }
}