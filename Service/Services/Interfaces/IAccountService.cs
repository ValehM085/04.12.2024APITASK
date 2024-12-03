using Service.Helpers.DTOs.Account;
using Service.Helpers.Responses;

namespace Service.Services.Interfaces
{
    public interface IAccountService
    {
        Task<SignUpResponse> SignUpAsync(SignUpDto user);
        Task<UserDto> GetUserByIdAsync(string id);
        Task DeleteAsync(string id);
        Task<SignInResponse> SignInAsync(SignInDto user);
    }
}
