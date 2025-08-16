using System.Formats.Asn1;
using ChilliCafe.Application.DTOs;
using ChilliCafe.Application.Interfaces;
using ChilliCafe.Domain.Entities;

namespace ChilliCafe.Application.Services;

/// <summary>
/// Implements the application logic for managing reservations.
/// </summary>
public class ReservationService(IReservationRepository reservationRepository, IUnitOfWork unitOfWork) : IReservationService
{
    // In a real app, you would also inject an IUnitOfWork or the DbContext to save changes.

    public async Task<Guid> CreateReservationAsync(CreateReservationRequest request)
    {
        // 1. Use the domain entity's factory method to create a new reservation.
        //    This ensures all business rules in the domain are enforced.
        var reservation = Reservation.Create(
            request.CustomerName,
            request.CustomerEmail,
            request.NumberOfGuests,
            request.ReservationDateTime.ToUniversalTime()
        );

        // 2. Add the new reservation to the repository.
        await reservationRepository.AddAsync(reservation);

        // 3. Save changes to the database.
        await unitOfWork.SaveChangesAsync();

        // 4. Return the ID of the newly created reservation.
        return reservation.Id;
    }

    public async Task<ReservationDto?> GetReservationByIdAsync(Guid reservationId)
    {
        var reservation = await reservationRepository.GetByIdAsync(reservationId);
        
        if (reservation is null)
        {
            return null;
        }
        
        return new ReservationDto
        {
            Id = reservation.Id,
            CustomerName = reservation.CustomerName,
            NumberOfGuests = reservation.NumberOfGuests,
            ReservationDateTime = reservation.ReservationDateTime,
            Status = reservation.Status.ToString()
        };
    }

    public async Task<List<ReservationDto>> GetReservationsByEmailAsync(string email)
    {
        var reservations = await reservationRepository.GetByEmailAsync(email);

        return reservations.Select(reservation => new ReservationDto
        {
            Id = reservation.Id,
            CustomerName = reservation.CustomerName,
            NumberOfGuests = reservation.NumberOfGuests,
            ReservationDateTime = reservation.ReservationDateTime,
            Status = reservation.Status.ToString()
        }).ToList();
    }
}