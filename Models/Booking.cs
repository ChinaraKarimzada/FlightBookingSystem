using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int FlightId { get; set; }

        [Required]
        [StringLength(10)]
        public string SeatNumber { get; set; } = string.Empty;

        [Required]
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("FlightId")]
        public virtual Flight? Flight { get; set; }

        // This will be linked to ApplicationUser from Identity
        public virtual ApplicationUser? User { get; set; }
    }
}