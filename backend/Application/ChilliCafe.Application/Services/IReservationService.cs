using ChilliCafe.Application.DTOs;
using ChilliCafe.Domain.Entities;

namespace ChilliCafe.Application.Services;

/// <summary>
/// Defines the contract for the application service handling reservation logic.
/// </summary>
public interface IReservationService
{
    Task<Guid> CreateReservationAsync(CreateReservationRequest request);
    Task<ReservationDto?> GetReservationByIdAsync(Guid reservationId);
    Task<List<ReservationDto>> GetReservationsByEmailAsync(string email);
}