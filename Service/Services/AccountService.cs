using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Repository.Exceptions;
using Service.Helpers.DTOs.Account;
using Service.Helpers.Responses;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IMapper _mapper;
        public AccountService(UserManager<AppUser> userManager,
                              IMapper mapper,
                              SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _mapper = mapper;
            _signInManager = signInManager;
        }

        public async Task DeleteAsync(string id)
        {
            var existUser = await _userManager.FindByIdAsync(id);

            if (existUser == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            
            await _userManager.DeleteAsync(existUser);
        }

        public async Task<UserDto> GetUserByIdAsync(string id)
        {
            var existUser = await _userManager.FindByIdAsync(id);

            if (existUser == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return _mapper.Map<UserDto>(existUser);
        }

        public async Task<SignInResponse> SignInAsync(SignInDto user)
        {
            ICollection<string> error = new List<string>();
            var existUser = await _userManager.FindByNameAsync(user.Username);

            if (existUser == null)
            {
                error.Add("Login Failed");
                return new SignInResponse { HasError = true, ErrorMessages = error };
            };
            var result = await _signInManager.PasswordSignInAsync(existUser, user.Password, false,false);
            if (!result.Succeeded)
            {
                error.Add("Login Failed");
                return new SignInResponse { HasError = true, ErrorMessages = error };
            };
            return new SignInResponse { HasError = false, ErrorMessages = null };

        }

        public async Task<SignUpResponse> SignUpAsync(SignUpDto user)
        {
            var result = await _userManager.CreateAsync(_mapper.Map<AppUser>(user));

            if (!result.Succeeded)
            {
                return new SignUpResponse { HasError = true, ErrorMessages = result.Errors.Select(x=>x.Description) };
            }
            return new SignUpResponse { HasError = false ,ErrorMessages = null};

        }
    }
}
