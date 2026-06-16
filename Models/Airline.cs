using System.ComponentModel.DataAnnotations;

namespace FlightBookingSystem.Models
{
    public class Airline
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Country { get; set; } = string.Empty;

        [StringLength(500)]
        public string? LogoUrl { get; set; }

        [StringLength(500)]
        public string? TailDesign { get; set; }

        // Navigation properties
        public virtual ICollection<Aircraft> Aircrafts { get; set; } = new List<Aircraft>();
        public virtual ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}