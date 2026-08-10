namespace RoomBookingSystem.Models
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public int Capacity { get; set; }
        public string Location { get; set; }
        public string? InsBy { get; set; }
        public string? UpdBy { get; set; }
        public DateTime? InsDt { get; set; }
        public DateTime? UpdDt { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
