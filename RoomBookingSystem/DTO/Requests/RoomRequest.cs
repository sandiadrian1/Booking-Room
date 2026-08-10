using System.ComponentModel.DataAnnotations;

namespace RoomBookingSystem.DTO.Requests
{
    public class RoomRequest
    {
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Room name required")]
        public string RoomName { get; set; }

        [Required(ErrorMessage = "Location  required")]
        public string Location { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0")]
        public int Capacity { get; set; }
        public string? InsBy { get; set; }
        public string? UpdBy { get; set; }
        public DateTime InsDt { get; set; } = DateTime.Now;
        public DateTime UpdDt { get; set; } = DateTime.Now;
    }
}
