using EventBooking.Application.DTOs;
using EventBooking.Application.Services;
using EventBooking.Domain.Entities;
using EventBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventBooking.Infrastructure.Services
{
    public class EventService : IEventService
    {
        private readonly ApplicationDbContext _context;

        public EventService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateEventAsync(CreateEventDto dto)
        {
            var newEvent = new Event
            {
                Title = dto.Title,
                Capacity = dto.Capacity,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = true
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return newEvent.Id;
        }

        public async Task<List<EventResponseDto>> GetAllEventsAsync()
        {
            return await _context.Events
                .Where(e => e.IsActive == true)
                .Include(e => e.Reservations)
                .Select(e => new EventResponseDto
                {
                    Id = e.Id,
                    Title = e.Title,
                    TotalCapacity = e.Capacity,
                    ConfirmedCount = e.Reservations.Count(r => r.Status == ReservationStatus.Confirmed),
                    HoldCount = e.Reservations.Count(r => r.Status == ReservationStatus.Hold && r.HoldExpiration > DateTime.UtcNow),
                    RemainingCapacity = e.Capacity - (
                        e.Reservations.Count(r => r.Status == ReservationStatus.Confirmed) +
                        e.Reservations.Count(r => r.Status == ReservationStatus.Hold && r.HoldExpiration > DateTime.UtcNow)
                    )
                }).ToListAsync();
        }

        public async Task<object> GetEventStatusAsync(int eventId)
        {
            var @event = await _context.Events
                .Include(e => e.Reservations) 
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (@event == null) return null;

            var confirmedCount = @event.Reservations.Count(r => r.Status == ReservationStatus.Confirmed);

            var activeHoldCount = @event.Reservations.Count(r =>
                r.Status == ReservationStatus.Hold && r.HoldExpiration > DateTime.UtcNow);

            var remainingCapacity = @event.Capacity - (confirmedCount + activeHoldCount);

            return new
            {
                EventTitle = @event.Title,
                TotalCapacity = @event.Capacity,
                ConfirmedSeats = confirmedCount,
                ActiveHoldSeats = activeHoldCount,
                AvailableCapacity = remainingCapacity,
                IsActive = @event.IsActive
            };
        }
    }
}
