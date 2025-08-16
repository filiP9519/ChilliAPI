using ChilliCafe.Application.DTOs;
using ChilliCafe.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChilliCafe.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController(IReservationService reservationService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(Guid), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationRequest request)
    {
        try
        {
            var reservationId = await reservationService.CreateReservationAsync(request);
            return CreatedAtAction(nameof(GetReservationById), new { id = reservationId }, new { id = reservationId });
        }
        catch (ArgumentException ex)
        {
            // This catches validation errors from the domain entity
            return BadRequest(ex.Message);
        }
        // You could add more specific catch blocks for other domain exceptions
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ReservationDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetReservationById(Guid id)
    {
        var reservation = await reservationService.GetReservationByIdAsync(id);

        if (reservation is null)
        {
            return NotFound();
        }

        return Ok(reservation);
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(List<ReservationDto>), 200)]
    public async Task<IActionResult> GetReservationsByEmail([FromQuery] string email)
    {
        var reservations = await reservationService.GetReservationsByEmailAsync(email);
        return Ok(reservations);
    }
}