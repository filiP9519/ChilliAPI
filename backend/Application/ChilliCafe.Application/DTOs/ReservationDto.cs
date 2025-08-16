namespace ChilliCafe.Application.DTOs;

public class ReservationDto
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int NumberOfGuests { get; set; }
    public DateTime ReservationDateTime { get; set; }
    public string Status { get; set; } = string.Empty;
}