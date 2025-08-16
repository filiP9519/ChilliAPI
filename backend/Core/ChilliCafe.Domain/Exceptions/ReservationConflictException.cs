namespace ChilliCafe.Domain.Exceptions;

/// <summary>
/// Custom exception to be thrown when a business rule related to
/// a reservation conflict is violated (e.g., double booking).
/// </summary>
public class ReservationConflictException : Exception
{
    public ReservationConflictException()
    {
    }

    public ReservationConflictException(string message)
        : base(message)
    {
    }

    public ReservationConflictException(string message, Exception inner)
        : base(message, inner)
    {
    }
}