using EventBooking.Application.DTOs;
using EventBooking.Application.Services;
using EventBooking.Domain.Entities;
using EventBooking.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {

        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpPost("hold")]
        public async Task<IActionResult> Hold([FromBody] CreateReservationDto dto)
        {
            var result = await _reservationService.HoldAsync(dto);
            return Ok(result);
        }
        [HttpPost("confirm/{id}")]
        public async Task<IActionResult> Confirm(int id)
        {
            var success = await _reservationService.ConfirmAsync(id);

            if (!success)
                return BadRequest(new { Message = "Onaylanamadı. Süreniz dolmuş olabilir veya kayıt geçersiz." });

            return Ok(new { Message = "Rezervasyonunuz başarıyla onaylandı!" });
        }

        
    }
}
