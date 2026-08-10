using System.ComponentModel.DataAnnotations;

namespace RoomBookingSystem.DTO.Requests
{
    public class BookingRequest
    {
        [Required]
        public int RoomId { get; set; }

        public int UserId { get; set; }

        [Required]
        public DateTime BookingDate { get; set; }

        public string Description { get; set; }
    }
}