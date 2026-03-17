using JwtAuthPractice.Business.Interfaces;
using JwtAuthPractice.Data.Models;
using JwtAuthPractice.Dto.AuthDtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace JwtAuthPractice.Business.Services
{
    public class AuthService : IAuthService
    {
       private readonly UserManager<ApplicationUser> _userManager;
       private readonly IConfiguration _config;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthService(UserManager<ApplicationUser> userManager, IConfiguration config, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _config = config;
            _roleManager=roleManager;
        }


        public async Task<string> Register(RegisterDto dto)
        {
            var userExist = await _userManager.FindByEmailAsync(dto.Email);

            if(userExist != null)
            {
                throw new Exception("Email Already Exist");
            }

            var user = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Email

            };

            var Result = await _userManager.CreateAsync(user, dto.Password);
            if (!Result.Succeeded)
            {
                throw new Exception("Registation failed");
            }
            if (dto.Email=="admin@123gmail.com" && dto.Password == "Admin@123")
            {
               await AssignRoleToUser(dto.Email,"Admin");
            }
            else
            {
               await AssignRoleToUser(dto.Email,"User");
            }


            if (Result.Succeeded)
            {
                return "User Create Successfully";
            }

            return "Failed";
        }

        public async Task<string> Login(LoginDto dto)
        {
            var userExist = await _userManager.FindByEmailAsync(dto.Email);

            if( userExist == null)
            {
                return "Invalid Credential";
            }

            var validPassword = await _userManager.CheckPasswordAsync(userExist, dto.Password);

            if (!validPassword)
            {
                return "Invalid Credential";
            }
            var role = await _userManager.GetRolesAsync(userExist);

            return GenerateToken(userExist,role);
        }

        private string GenerateToken(ApplicationUser user,IList<string> role)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email,user.Email),
                new Claim(ClaimTypes.NameIdentifier,user.Id),
            };
            foreach(var r in role)
            {
                claims.Add(new Claim(ClaimTypes.Role,r));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])

             );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        private async Task<bool> AssignRoleToUser(string email,string role)
        {
            var userExist =await _userManager.FindByEmailAsync(email);
            if (userExist == null)
            {
                return false;
            }
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
            await _userManager.AddToRoleAsync(userExist,role);
            return true;
        }
    }
}
