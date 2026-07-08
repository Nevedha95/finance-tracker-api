using FinanceTracker.Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTracker.Application.Interfaces
{
    public interface IAuthService
    {
        public Task<LoginResponseDto> LoginAsync(LoginDto dto);
        //can add uesrresponse dto also
        public Task RegisterAsync(RegisterDto dto);
    }
}
