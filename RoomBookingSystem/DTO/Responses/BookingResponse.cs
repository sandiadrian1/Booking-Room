using RoomBookingSystem.Models;

public class BookingResponse
{
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public string RoomName { get; set; }

    public int UserId { get; set; }
    public string UserName { get; set; }

    public DateTime BookingDate { get; set; }
    public string? Description { get; set; }

    public BookingStatus Status { get; set; }
}