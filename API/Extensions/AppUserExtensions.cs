using Api.DTOs;
using Api.Interfaces;
using Api.Services;
using DatingApp.Entities;
using System.ComponentModel;

namespace Api.Extensions
{
    public static class AppUserExtensions
    {
        public static UserDto ToDto(this AppUser user, ITokenService tokenService )
        {
            return new UserDto
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = tokenService.CreateToken(user)
            };
        }
    }
}
