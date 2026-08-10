namespace RoomBookingSystem.Models
{
    public enum BookingStatus
    {
        Pending,
        Approved,
        Rejected
    }
    public class Booking
    {
        public int BookingId { get; set; }
        public int RoomId { get; set; }
        public int UserId { get; set; }
        public DateTime BookingDate { get; set; }
        public string Description { get; set; }
        public DateTime InsDt { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public Room Room { get; set; }
        public User User { get; set; }
    }
}
