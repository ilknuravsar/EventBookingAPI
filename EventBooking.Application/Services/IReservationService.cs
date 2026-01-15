using EventBooking.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBooking.Application.Services
{
    public interface IReservationService
    {
        Task<object> HoldAsync(CreateReservationDto dto);
        Task<bool> ConfirmAsync(int reservationId);

        
    }
}
