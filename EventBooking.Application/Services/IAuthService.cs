using EventBooking.Application.DTOs;
using EventBooking.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBooking.Application.Services
{
    public interface IAuthService
    {
        Task<int> RegisterAsync(RegisterDto dto);
        Task<string?> LoginAsync(string email, string password); 
    }
}
