using ConnectApp.Domains.Auths;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConnectApp.Api.Controllers
{



    [Authorize]
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        private readonly IGetCredential _currentUser;

        public TestController(IGetCredential currentUser)
        {
            _currentUser = currentUser;
        }

        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var cred = await _currentUser.GetAsync();

            return Ok(new
            {
                cred.UserId,
                cred.UserName,
                cred.AccountId,
                cred.AccountName,
                cred.Roles
            });
        }
        [Authorize]
        [HttpGet("me-twice")]
        public async Task<IActionResult> MeTwice()
        {
            var c1 = await _currentUser.GetAsync();
            var c2 = await _currentUser.GetAsync();

            return Ok(new
            {
                First = new { c1.UserId, c1.UserName },
                Second = new { c2.UserId, c2.UserName }
            });
        }
    }

}

