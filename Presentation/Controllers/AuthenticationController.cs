
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;
using Shared.DataTransferObject.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IConfiguration _configuration;

        public AuthenticationController(IAuthenticationService authenticationService,
            IConfiguration configuration)
        {
            _authenticationService = authenticationService;
            _configuration = configuration;
        }

        #region Login

        // Login
        // POST: BaseUrl/api/Authentication/login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
        {
            var Result = await _authenticationService.LoginAsync(loginDTO);
            return HandleResult(Result);
        }

        #endregion

        #region Login With Google

        [HttpGet("google-login")]
        public IActionResult GoogleLogin()
        {
            var redirectUrl = Url.Action("GoogleResponse", "Authentication");

            var properties = _authenticationService.ConfigureExternalLogins("Google", redirectUrl!);

            return Challenge(properties, "Google");
        }

        [HttpGet("google-response")]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await _authenticationService.ExternalLoginAsync();

            if (result.IsSuccess)
            {
                //var token = result.Value.Token;
                //var displayName = result.Value.DisplayName;
                //var clientUrl = _configuration["URLs:ApiUrl"]; 

                //return Redirect($"{clientUrl}google-auth?token={token}&name={displayName}");
                return Ok(new
                {
                    Message = "Success!",
                    Token = result.Value.Token,
                    User = result.Value.DisplayName
                });
            }

            return BadRequest(result.Errors);
        }

        #endregion

        #region Register

        // Register
        // POST: BaseUrl/api/Authentication/register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO registerDTO)
        {
            var Result = await _authenticationService.RegisterAsync(registerDTO);
            return HandleResult(Result);
        }

        #endregion

        #region CheckEmail

        [HttpGet("EmailExists")]

        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var Result = await _authenticationService.CheckEmailAsync(email);
            return Ok(Result);
        }

        #endregion

        #region CurrentUser

        [Authorize]
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDTO>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email)!;

            var Result = await _authenticationService.GetUserByEmailAsync(Email);

            return HandleResult(Result);
        }

        #endregion  

    }
}
