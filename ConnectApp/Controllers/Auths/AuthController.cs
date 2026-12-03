using ConnectApp.Api.Controllers.Base;
using ConnectApp.Domains.Accounts;
using ConnectApp.Domains.Auths;
using ConnectApp.Domains.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConnectApp.Api.Controllers.Auths
{
    [Route("auth/")]
    //[ApiExplorerSettings(IgnoreApi =true)]

    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            this._authService = authService;
        }


        [HttpPost("sign-in")]
        [AllowAnonymous]
        public async Task<IActionResult> SignInAsync([FromBody] AuthParams authParams)
        {
            try
            {
                var result = await _authService.SignInAsync(authParams);
                return await CreateGetResponse(result);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }
            //var result = await _authService.SignInAsync(authParams);

            //if (_authService.HasErrors())
            //{
            //    var error = new ResultMessage
            //    {
            //        Code = _authService.Errors[0].Code,
            //        Text = _authService.Errors[0].Text
            //    };
            //    return Unauthorized(error);
            //}
            //else if (result is null)
            //{
            //    return BadRequest(new ResultMessage
            //    {
            //        Code = "400",
            //        Text = "Usuário ou senha inválidos"
            //    });
            //}

            //return Ok(result);
        }

        [HttpPost("check-login")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckLogin([FromBody] AuthCheck request)
        {
            try
            {
                var exists = await _authService.LoginExistsAsync(request);
                return await CreateGetResponse(exists);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }

        }


        [HttpPost("validate-token")]
        [AllowAnonymous]
        public async Task<IActionResult> ValidateToken([FromBody] string request)
        {
            var result = await _authService.ValidateTokenAsync(request);

            return Ok(new
            {
                code = result.Data?.Code ?? 200,
                message = result.Success ? "Sucesso" : result.Message,
                data = result.Data
                
            });
        }


        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterAsync([FromBody] SignUpParams signUpParams)
        {
            try
            {
                var result = await _authService.RegisterAsync(signUpParams);
                return await CreatePostResponse(result);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }
        }
    }
}