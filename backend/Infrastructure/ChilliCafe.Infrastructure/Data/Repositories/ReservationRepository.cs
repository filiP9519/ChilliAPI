using ChilliCafe.Application.Interfaces;
using ChilliCafe.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChilliCafe.Infrastructure.Data.Repositories;

/// <summary>
/// Implements the IReservationRepository interface using Entity Framework Core.
/// </summary>
public class ReservationRepository(ChilliCafeDbContext context) : IReservationRepository
{
    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await context.Reservations.FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        await context.Reservations.AddAsync(reservation, cancellationToken);
    }

    public async Task<List<Reservation>> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await context.Reservations
            .Where(r => r.CustomerEmail == email)
            .ToListAsync(cancellationToken);
    }
}