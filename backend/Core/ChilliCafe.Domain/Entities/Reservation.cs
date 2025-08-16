using ChilliCafe.Domain.Enums;

namespace ChilliCafe.Domain.Entities;

public class Reservation
{
    // Properties
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; }
    public string CustomerEmail { get; private set; }
    public int NumberOfGuests { get; private set; }
    public DateTime ReservationDateTime { get; private set; }
    public ReservationStatus Status { get; private set; }

    /// <summary>
    /// Private constructor for Entity Framework or other ORMs.
    /// </summary>
    private Reservation() { }

    /// <summary>
    /// Factory method to create a new reservation in a valid initial state.
    /// </summary>
    public static Reservation Create(string customerName, string customerEmail, int numberOfGuests, DateTime reservationDateTime)
    {
        // --- Business Rule Enforcement ---
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name cannot be empty.", nameof(customerName));

        if (numberOfGuests <= 0)
            throw new ArgumentException("Number of guests must be positive.", nameof(numberOfGuests));

        if (reservationDateTime < DateTime.UtcNow)
            throw new ArgumentException("Reservation cannot be in the past.", nameof(reservationDateTime));

        return new Reservation
        {
            Id = Guid.NewGuid(),
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            NumberOfGuests = numberOfGuests,
            ReservationDateTime = reservationDateTime,
            Status = ReservationStatus.Pending // Always start as Pending
        };
    }
    
    // --- Business Logic Methods ---
    
    /// <summary>
    /// Confirms a pending reservation.
    /// </summary>
    public void Confirm()
    {
        // Business Rule: Only a Pending reservation can be confirmed.
        if (Status != ReservationStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending reservation can be confirmed.");
        }
        Status = ReservationStatus.Confirmed;
    }

    /// <summary>
    /// Cancels a reservation.
    /// </summary>
    public void Cancel()
    {
        // Business Rule: A completed or already cancelled reservation cannot be cancelled again.
        if (Status == ReservationStatus.Completed || Status == ReservationStatus.Cancelled)
        {
            throw new InvalidOperationException("Cannot cancel a completed or already cancelled reservation.");
        }
        Status = ReservationStatus.Cancelled;
    }

}