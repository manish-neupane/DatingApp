using Api.DTOs;
using Api.Interfaces;
using DatingApp.Data;
using DatingApp.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Api.Controllers
{
    public class AccountController(
        AppDbContext  _context,
        ITokenService _tokenService
    ) : BaseApiController
    {
        [HttpPost("register")]
        public async Task<ActionResult<MvUser>> Register(MvRegister register)
        {
            if (await EmailExists(register.Email))
                return BadRequest("duplicate email");

            using var hmac = new HMACSHA512();

            var user = new AppUser
            {
                DisplayName = register.DisplayName,
                Email = register.Email,
                PasswordHash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(register.Password)
                ),
                PasswordSalt = hmac.Key
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new MvUser
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = _tokenService.CreateToken(user)
            };
        }

        [HttpPost("login")]
        public async Task<ActionResult<MvUser>> Login(LoginDto login)
        {
            var user = await _context.Users
                .SingleOrDefaultAsync(x => x.Email.ToLower() == login.Email.ToLower());

            if (user == null)
                return Unauthorized("Invalid email Address");

            using var hmac = new HMACSHA512(user.PasswordSalt);

            var computedHash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(login.Password)
            );

            for (var i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i])
                    return Unauthorized("Invalid password");
            }

            return new MvUser
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = _tokenService.CreateToken(user)
            };
        }

        private async Task<bool> EmailExists(string email)
        {
            return await _context.Users
                .AnyAsync(x => x.Email.ToLower() == email.ToLower());
        }
    }
}