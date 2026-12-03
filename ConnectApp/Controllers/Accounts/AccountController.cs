using ConnectApp.Api.Controllers.Base;
using ConnectApp.Domains.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConnectApp.Api.Controllers.Accounts
{
    [Route("account")]
    [ApiController]
    [Authorize]
    //[ApiExplorerSettings(IgnoreApi = true)]
    public class AccountController : BaseController
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAccount(Guid id)
        {
            try
            {
                var accountResult = await _accountService.GetAccountByIdAsync(id);
                return await CreateGetResponse(accountResult);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAccounts()
        {
            try
            {
                var accountResult = await _accountService.GetAllAccountsAsync();
                return await CreateGetResponse(accountResult);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync([FromBody] AccountParams account, Guid id)
        {
            try
            {
                var accountResult = await _accountService.UpdateAccountByIdAsync(account, id);
                return await CreateGetResponse(accountResult);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }
        }

        [HttpPost("")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateAccountAsync([FromBody] AccountParams account)
        {
            try
            {
                var accountResult = await _accountService.CreateAccountAsync(account);
                return await CreatePostResponse(accountResult);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccountById(Guid id)
        {
            try
            {
                var accountResult = await _accountService.DeleteAccountByIdAsync(id);
                return await CreateGetResponse(accountResult);
            }
            catch (Exception e)
            {
                return await CreateExceptionResponse(e);
            }
        }
    }
}
