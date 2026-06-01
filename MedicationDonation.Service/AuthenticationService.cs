using Domain.Entities.Identityodule;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using Shared.CommonResult;
using Shared.DataTransferObject.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using IAuthenticationService = ServiceAbstraction.IAuthenticationService;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace Service
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthenticationService(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            SignInManager<ApplicationUser> signInManager
            )
        {
            _userManager = userManager;
            _configuration = configuration;
            _signInManager = signInManager;
        }

        #region Login

        public async Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO)
        {
            var User = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (User is null)
                return Error.InvalidCrendentials("User.InvalidCrendentials");

            var IsPasswordValid = await _userManager.CheckPasswordAsync(User, loginDTO.Password);
            if (!IsPasswordValid)
                return Error.InvalidCrendentials("User.InvalidCrendentials");

            var Token = await CreateTokenAsync(User);

            return new UserDTO(User.Email!, User.DisplayName, Token);
        }

        #endregion

        #region Login With Google

        public AuthenticationProperties ConfigureExternalLogins(string provider, string redirectUrl)
        {
            return _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        }

        public async Task<Result<UserDTO>> ExternalLoginAsync()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return Error.Failure("Google.DataNotFound", "Google data not available");

            var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false);

            ApplicationUser user;
            if (signInResult.Succeeded)
            {
                user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            }
            else
            {
                var email = info.Principal.FindFirstValue(ClaimTypes.Email);
                var name = info.Principal.FindFirstValue(ClaimTypes.Name);

                user = new ApplicationUser { UserName = email, Email = email, DisplayName = name };
                await _userManager.CreateAsync(user);
                await _userManager.AddLoginAsync(user, info);
            }

            var token = await CreateTokenAsync(user); 

            return Result<UserDTO>.Ok(new UserDTO(user.Email!, user.DisplayName, token));
        }

        #endregion

        #region Register

        public async Task<Result<UserDTO>> RegisterAsync(RegisterDTO registerDTO)
        {

            var User = new ApplicationUser
            {
                Email = registerDTO.Email,
                DisplayName = registerDTO.DisplayName,
                PhoneNumber = registerDTO.PhoneNumber,
                UserName = registerDTO.UserName
            };

            var identityResult = await _userManager.CreateAsync(User, registerDTO.Password);

            if (identityResult.Succeeded)
            {
                var Token = await CreateTokenAsync(User);
                return new UserDTO(User.Email, User.DisplayName, Token);
            }

            return identityResult.Errors.Select(E => Error.validation(E.Code, E.Description)).ToList();

        }

        #endregion

        #region CheckEmail

        public async Task<bool> CheckEmailAsync(string email)
        {
            var User = await _userManager.FindByEmailAsync(email);

            return User != null;
        }

        #endregion

        #region GetUserByEmail

        public async Task<Result<UserDTO>> GetUserByEmailAsync(string email)
        {
            var User = await _userManager.FindByEmailAsync(email);

            if (User is null)
                return Error.NotFound("User.NotFound", $"No User With Email {email} Was Found");

            return new UserDTO(User.Email, User.DisplayName, await CreateTokenAsync(User));
        }

        #endregion

        #region Helper

        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            // Token [Issuer, Audience, Claims, Expires, SigningCredentials ]

            #region Claims

            var Claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName!),
            };

            var Roles = await _userManager.GetRolesAsync(user);
            foreach (var Role in Roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, Role));
            }

            #endregion

            #region Credentials

            var SecretKey = _configuration["JWTOptions:SecretKey"];

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));

            var Cred = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

            #endregion

            var Token = new JwtSecurityToken(
                issuer: _configuration["JWTOptions:Issuer"],
                audience: _configuration["JWTOptions:Audience"],
                expires: DateTime.UtcNow.AddHours(1),
                claims: Claims,
                signingCredentials: Cred
            );

            return new JwtSecurityTokenHandler().WriteToken(Token);
        }

        #endregion

    }
}
