using Microsoft.AspNetCore.Mvc;
using Service.Helpers.DTOs.Account;
using Service.Services.Interfaces;

namespace Onion_Api.Controllers.UI
{
    public class AccountController : BaseController
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpDto request)
        {
            var result = await _accountService.SignUpAsync(request);

            if (result.HasError)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute]string id)
        {

            var user = await _accountService.GetUserByIdAsync(id);
            return Ok(user);
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete]
        public async Task<IActionResult> Delete([FromRoute]string id)
        {
            await _accountService.DeleteAsync(id);
            return Ok();
        }
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPost]
        public async Task<IActionResult> SignIn([FromForm]SignInDto request)
        {
            var result = await _accountService.SignInAsync(request);
            if (result.HasError) return BadRequest(result);
            return Ok(result);
        }
    }
}
