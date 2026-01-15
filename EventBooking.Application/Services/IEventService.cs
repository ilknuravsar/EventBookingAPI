using EventBooking.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBooking.Application.Services
{
    public interface IEventService
    {
        Task<List<EventResponseDto>> GetAllEventsAsync();
        Task<int> CreateEventAsync(CreateEventDto dto);
        Task<object> GetEventStatusAsync(int eventId);

    }
}
