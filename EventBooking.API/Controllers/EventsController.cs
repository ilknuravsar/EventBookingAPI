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
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("createEvent")]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventDto dto)
        {
            var eventId = await _eventService.CreateEventAsync(dto);
            return Ok(new { Message = "Etkinlik oluşturuldu", Id = eventId });
        }

        [AllowAnonymous]
        [HttpGet("getEvents")]
        public async Task<IActionResult> GetEvents()
        {
            var result = await _eventService.GetAllEventsAsync();
            return Ok(result);
        }

        [HttpGet("{id}/status")]
        public async Task<IActionResult> GetStatus(int id)
        {
            var status = await _eventService.GetEventStatusAsync(id);

            if (status == null)
                return NotFound(new { Message = "Etkinlik bulunamadı." });

            return Ok(status);
        }
    }
}