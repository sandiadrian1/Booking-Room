namespace RoomBookingSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Passwd { get; set; }
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; }
        public DateTime InsDt { get; set; }
        public string Email { get; set; }   

        public ICollection<Booking> Bookings { get; set; }
    }
}
