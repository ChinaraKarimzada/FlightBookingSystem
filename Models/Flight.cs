using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingSystem.Models
{
    public class Flight
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string FlightNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Destination { get; set; } = string.Empty;

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Required]
        [Range(1, 1000)]
        public int TotalSeats { get; set; }

        // Foreign Keys
        [Required]
        public int AircraftId { get; set; }

        [Required]
        public int AirlineId { get; set; }

        // Navigation properties
        [ForeignKey("AircraftId")]
        public virtual Aircraft? Aircraft { get; set; }

        [ForeignKey("AirlineId")]
        public virtual Airline? Airline { get; set; }

        public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>();
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}