using ChilliCafe.Domain.Entities;

namespace ChilliCafe.Application.Interfaces;

/// <summary>
/// Defines the contract for reservation data access operations.
/// </summary>
public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task<List<Reservation>> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}