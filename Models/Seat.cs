using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingSystem.Models
{
    public class Seat
    {
        public int Id { get; set; }

        [Required]
        public int FlightId { get; set; }

        [Required]
        [StringLength(10)]
        public string SeatNumber { get; set; } = string.Empty;

        public bool IsBooked { get; set; } = false;

        // Navigation property
        [ForeignKey("FlightId")]
        public virtual Flight? Flight { get; set; }
    }
}