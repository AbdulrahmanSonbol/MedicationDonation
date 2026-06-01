using Microsoft.AspNetCore.Authentication;
using Shared.CommonResult;
using Shared.DataTransferObject.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IAuthenticationService
    {
        //  Login
        // Email, Passwrod => Token, DisplayName, Email
        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);

        // Register
        // Email, Passwrod, UserName, DisplayName, PhoneNumber, => Token, DisplayName, Email
        Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO);

        Task<bool> CheckEmailAsync(string email);

        Task<Result<UserDTO>> GetUserByEmailAsync(string email);

        AuthenticationProperties ConfigureExternalLogins(string provider, string redirectUrl);

        Task<Result<UserDTO>> ExternalLoginAsync();
    }
}
