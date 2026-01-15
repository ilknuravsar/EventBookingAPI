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
    public class ReservationService : IReservationService
    {
        private readonly ApplicationDbContext _context;

        public ReservationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<object> HoldAsync(CreateReservationDto dto) 
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var @event = await _context.Events.FindAsync(dto.EventId);
                if (@event == null) throw new Exception("Etkinlik bulunamadı.");

                if (!@event.IsActive) throw new Exception("Bu etkinlik şu an rezervasyona kapalıdır.");

                var currentUsage = await _context.Reservations.CountAsync(r =>
                    r.EventId == dto.EventId &&
                    (r.Status == ReservationStatus.Confirmed || (r.Status == ReservationStatus.Hold && r.HoldExpiration > DateTime.UtcNow)));

                if (currentUsage >= @event.Capacity) throw new Exception("Kapasite dolu.");

                var reservation = new Reservation
                {
                    EventId = dto.EventId,
                    UserId = dto.UserId, 
                    Status = ReservationStatus.Hold,
                    HoldExpiration = DateTime.UtcNow.AddMinutes(5),
                    CreatedAt = DateTime.UtcNow
                };

                _context.Reservations.Add(reservation);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new { ReservationId = reservation.Id, ExpireAt = reservation.HoldExpiration };
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ConfirmAsync(int reservationId)
        {
            var res = await _context.Reservations.FindAsync(reservationId);
            if (res == null || res.Status != ReservationStatus.Hold || res.HoldExpiration < DateTime.UtcNow)
                return false;

            res.Status = ReservationStatus.Confirmed;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
