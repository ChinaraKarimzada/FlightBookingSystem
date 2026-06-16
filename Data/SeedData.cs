using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using FlightBookingSystem.Data;
using FlightBookingSystem.Models;
using FlightBookingSystem.Services;

namespace FlightBookingSystem.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var seatService = serviceProvider.GetRequiredService<ISeatService>();

            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed Roles
            await SeedRoles(roleManager);

            // Seed Users
            await SeedUsers(userManager);

            // Seed Airlines
            await SeedAirlines(context);

            // Seed Aircrafts
            await SeedAircrafts(context);

            // Seed Flights
            await SeedFlights(context);

            // Generate seats for all flights
            await GenerateSeats(context, seatService);
        }

        private static async Task SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task SeedUsers(UserManager<ApplicationUser> userManager)
        {
            // Create Admin user
            if (await userManager.FindByEmailAsync("admin@flightbooking.com") == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@flightbooking.com",
                    Email = "admin@flightbooking.com",
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create regular user
            if (await userManager.FindByEmailAsync("user@flightbooking.com") == null)
            {
                var regularUser = new ApplicationUser
                {
                    UserName = "user@flightbooking.com",
                    Email = "user@flightbooking.com",
                    FirstName = "John",
                    LastName = "Doe",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(regularUser, "User@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(regularUser, "User");
                }
            }
        }

        private static async Task SeedAirlines(ApplicationDbContext context)
        {
            if (await context.Airlines.AnyAsync())
            {
                return; // Already seeded
            }

            var airlines = new[]
            {
                new Airline
                {
                    Name = "Philippine Airlines (PAL)",
                    Country = "Philippines",
                    LogoUrl = "/images/airlines/pal-logo.png",
                    TailDesign = "/images/airlines/pal-tail.png"
                },
                new Airline
                {
                    Name = "Cebu Pacific",
                    Country = "Philippines",
                    LogoUrl = "/images/airlines/cebupacific-logo.png",
                    TailDesign = "/images/airlines/cebupacific-tail.png"
                },
                new Airline
                {
                    Name = "AirAsia Philippines",
                    Country = "Philippines",
                    LogoUrl = "/images/airlines/airasia-logo.png",
                    TailDesign = "/images/airlines/airasia-tail.png"
                },
                new Airline
                {
                    Name = "Singapore Airlines",
                    Country = "Singapore",
                    LogoUrl = "/images/airlines/singapore-logo.png",
                    TailDesign = "/images/airlines/singapore-tail.png"
                }
            };

            context.Airlines.AddRange(airlines);
            await context.SaveChangesAsync();
        }

        private static async Task SeedAircrafts(ApplicationDbContext context)
        {
            if (await context.Aircrafts.AnyAsync())
            {
                return; // Already seeded
            }

            var airlines = await context.Airlines.ToListAsync();

            var aircrafts = new List<Aircraft>();

            // PAL Aircrafts
            var pal = airlines.First(a => a.Name.Contains("PAL"));
            aircrafts.AddRange(new[]
            {
                new Aircraft
                {
                    Model = "Airbus A350-900",
                    Manufacturer = "Airbus",
                    SeatCapacity = 295,
                    AirlineId = pal.Id,
                    TailImage = "/images/aircrafts/pal-a350.png"
                },
                new Aircraft
                {
                    Model = "Boeing 777-300ER",
                    Manufacturer = "Boeing",
                    SeatCapacity = 370,
                    AirlineId = pal.Id,
                    TailImage = "/images/aircrafts/pal-777.png"
                }
            });

            // Cebu Pacific Aircrafts
            var cebu = airlines.First(a => a.Name.Contains("Cebu"));
            aircrafts.AddRange(new[]
            {
                new Aircraft
                {
                    Model = "Airbus A320",
                    Manufacturer = "Airbus",
                    SeatCapacity = 180,
                    AirlineId = cebu.Id,
                    TailImage = "/images/aircrafts/cebu-a320.png"
                },
                new Aircraft
                {
                    Model = "Airbus A330",
                    Manufacturer = "Airbus",
                    SeatCapacity = 436,
                    AirlineId = cebu.Id,
                    TailImage = "/images/aircrafts/cebu-a330.png"
                }
            });

            // AirAsia Aircrafts
            var airasia = airlines.First(a => a.Name.Contains("AirAsia"));
            aircrafts.Add(new Aircraft
            {
                Model = "Airbus A320",
                Manufacturer = "Airbus",
                SeatCapacity = 180,
                AirlineId = airasia.Id,
                TailImage = "/images/aircrafts/airasia-a320.png"
            });

            // Singapore Airlines Aircrafts
            var singapore = airlines.First(a => a.Name.Contains("Singapore"));
            aircrafts.Add(new Aircraft
            {
                Model = "Boeing 787-10",
                Manufacturer = "Boeing",
                SeatCapacity = 337,
                AirlineId = singapore.Id,
                TailImage = "/images/aircrafts/singapore-787.png"
            });

            context.Aircrafts.AddRange(aircrafts);
            await context.SaveChangesAsync();
        }

        private static async Task SeedFlights(ApplicationDbContext context)
        {
            if (await context.Flights.AnyAsync())
            {
                return; // Already seeded
            }

            var airlines = await context.Airlines.Include(a => a.Aircrafts).ToListAsync();
            var flights = new List<Flight>();

            // PAL Flights
            var pal = airlines.First(a => a.Name.Contains("PAL"));
            var palAircraft = pal.Aircrafts.First();
            flights.AddRange(new[]
            {
                new Flight
                {
                    FlightNumber = "PR101",
                    Origin = "Manila",
                    Destination = "Cebu",
                    DepartureTime = DateTime.Now.AddDays(1).Date.AddHours(8),
                    ArrivalTime = DateTime.Now.AddDays(1).Date.AddHours(9).AddMinutes(30),
                    TotalSeats = palAircraft.SeatCapacity,
                    AircraftId = palAircraft.Id,
                    AirlineId = pal.Id
                },
                new Flight
                {
                    FlightNumber = "PR102",
                    Origin = "Manila",
                    Destination = "Davao",
                    DepartureTime = DateTime.Now.AddDays(2).Date.AddHours(10),
                    ArrivalTime = DateTime.Now.AddDays(2).Date.AddHours(12).AddMinutes(15),
                    TotalSeats = palAircraft.SeatCapacity,
                    AircraftId = palAircraft.Id,
                    AirlineId = pal.Id
                }
            });

            // Cebu Pacific Flights
            var cebu = airlines.First(a => a.Name.Contains("Cebu"));
            var cebuAircraft = cebu.Aircrafts.First();
            flights.AddRange(new[]
            {
                new Flight
                {
                    FlightNumber = "5J201",
                    Origin = "Manila",
                    Destination = "Cebu",
                    DepartureTime = DateTime.Now.AddDays(1).Date.AddHours(14),
                    ArrivalTime = DateTime.Now.AddDays(1).Date.AddHours(15).AddMinutes(30),
                    TotalSeats = cebuAircraft.SeatCapacity,
                    AircraftId = cebuAircraft.Id,
                    AirlineId = cebu.Id
                },
                new Flight
                {
                    FlightNumber = "5J202",
                    Origin = "Cebu",
                    Destination = "Manila",
                    DepartureTime = DateTime.Now.AddDays(3).Date.AddHours(16),
                    ArrivalTime = DateTime.Now.AddDays(3).Date.AddHours(17).AddMinutes(30),
                    TotalSeats = cebuAircraft.SeatCapacity,
                    AircraftId = cebuAircraft.Id,
                    AirlineId = cebu.Id
                }
            });

            // AirAsia Flights
            var airasia = airlines.First(a => a.Name.Contains("AirAsia"));
            var airasiaAircraft = airasia.Aircrafts.First();
            flights.Add(new Flight
            {
                FlightNumber = "Z2301",
                Origin = "Manila",
                Destination = "Boracay",
                DepartureTime = DateTime.Now.AddDays(1).Date.AddHours(11),
                ArrivalTime = DateTime.Now.AddDays(1).Date.AddHours(12).AddMinutes(15),
                TotalSeats = airasiaAircraft.SeatCapacity,
                AircraftId = airasiaAircraft.Id,
                AirlineId = airasia.Id
            });

            context.Flights.AddRange(flights);
            await context.SaveChangesAsync();
        }

        private static async Task GenerateSeats(ApplicationDbContext context, ISeatService seatService)
        {
            var flights = await context.Flights.ToListAsync();

            foreach (var flight in flights)
            {
                await seatService.GenerateSeatsForFlight(flight.Id);
            }
        }
    }
}