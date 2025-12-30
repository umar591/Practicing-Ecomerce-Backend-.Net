// using Microsoft.EntityFrameworkCore;
// using Microsoft.AspNetCore.Mvc;
// using Ecomerce.DTOs.Auth;
// using Ecomerce.Data;
// using BCrypt.Net;
// using Ecomerce.Models;
// using Ecomerce.Enums;
// using Ecomerce.Helper;

// namespace Ecomerce.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class AuthController : ControllerBase
//     {
//         private readonly AppDbContext _context;
//         private readonly JWTGenerate _JWTGenerateToken;
//         public AuthController(AppDbContext context, JWTGenerate JWTGenerateToken)
//         {
//             _context = context;
//             _JWTGenerateToken = JWTGenerateToken;
//         }

//         [HttpPost("register")]
//         public async Task<IActionResult> RegisterUser([FromBody] UserRegisterDto dto)
//         {
//             if (!ModelState.IsValid)
//                 return BadRequest($"This is Bad Request \n {ModelState}");

//             var checkUser = await _context.Users.FirstOrDefaultAsync(i => i.Email == dto.Email);
//             if (checkUser != null)
//             {
//                 return BadRequest("User Already Exists Against these Email");
//             }

//             var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

//             var user = new User
//             {
//                 Name = dto.Name,
//                 Email = dto.Email,
//                 Phone = dto.Phone,
//                 Address = dto.Address,
//                 Password = passwordHash,
//                 UserRole = UserRoleEnum.User,
//             };

//             await _context.Users.AddAsync(user);
//             await _context.SaveChangesAsync();

//             return Ok();

//         }

//         [HttpPost("login")]
//         public async Task<IActionResult> Login([FromBody] UserLogingDto dto)
//         {
//             if (!ModelState.IsValid)
//                 return BadRequest($"This is Bad Request \n {ModelState}");

//             var user = await _context.Users.FirstOrDefaultAsync(i => i.Email == dto.Email);
//             if (user == null)
//             {
//                 return BadRequest("User Not Register Or Invalid Email");
//             }
//             bool checkPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);

//             if (!checkPassword)
//             {
//                 return BadRequest("Invalid Password");
//             }

//             var token = _JWTGenerateToken.GenerateToken(user);

//             return Ok(new
//             {
//                 Token = token,
//                 user.Name,
//                 user.Email,
//                 user.Phone,
//                 user.Address,
//                 user.UserRole
//             });

//         }
//     }
// }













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