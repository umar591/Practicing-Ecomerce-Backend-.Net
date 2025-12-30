using Ecomerce.Models;
using Ecomerce.DTOs.Auth;
using Ecomerce.Helper;

namespace Ecomerce.Services.Interfaces
{
    public interface IAuthService
    {
       Task<object> RegisterUserAsync(UserRegisterDto dto);
        Task<object> LoginAsync(UserLogingDto dto);
    }
}