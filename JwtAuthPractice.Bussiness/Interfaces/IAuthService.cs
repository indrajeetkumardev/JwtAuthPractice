using JwtAuthPractice.Dto.AuthDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JwtAuthPractice.Business.Interfaces
{
    public interface IAuthService
    {
        Task<string> Register(RegisterDto dto);

        Task<string> Login(LoginDto dto);
    }
}
