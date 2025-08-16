namespace ChilliCafe.Application.DTOs;

/// <summary>
/// Data Transfer Object for receiving a new reservation request from the client.
/// </summary>
public class CreateReservationRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public int NumberOfGuests { get; set; }
    public DateTime ReservationDateTime { get; set; }
}