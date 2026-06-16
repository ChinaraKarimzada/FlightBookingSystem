using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBookingSystem.Models
{
    public class Aircraft
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Model { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000)]
        public int SeatCapacity { get; set; }

        [StringLength(500)]
        public string? TailImage { get; set; }

        // Foreign Key
        [Required]
        public int AirlineId { get; set; }

        // Navigation properties
        [ForeignKey("AirlineId")]
        public virtual Airline? Airline { get; set; }
        
        public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}