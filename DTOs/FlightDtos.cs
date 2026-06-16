namespace FlightBookingSystem.DTOs
{
    public class AirlineDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? TailDesign { get; set; }
    }

    public class AircraftDto
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public int SeatCapacity { get; set; }
        public string? TailImage { get; set; }
        public int AirlineId { get; set; }
        public string? AirlineName { get; set; }
    }

    public class FlightDto
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public int AircraftId { get; set; }
        public string? AircraftModel { get; set; }
        public int AirlineId { get; set; }
        public string? AirlineName { get; set; }
        public string? AirlineLogoUrl { get; set; }
    }

    public class FlightSearchDto
    {
        public string? From { get; set; }
        public string? To { get; set; }
        public DateTime? Date { get; set; }
        public string? Airline { get; set; }
    }

    public class SeatDto
    {
        public int Id { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public bool IsBooked { get; set; }
    }

    public class BookingDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public string? AirlineName { get; set; }
    }

    public class CreateBookingDto
    {
        public int FlightId { get; set; }
        public string SeatNumber { get; set; } = string.Empty;
    }
}