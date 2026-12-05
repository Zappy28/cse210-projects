using System;
using System.Security.Cryptography;

class Program
{
    
    static void Main(string[] args)
    {
        Console.WriteLine("===== AIRLINE RESERVATION SYSTEM TEST =====\n");

        // ========================================
        // TEST 1: AIRPORTS
        // ========================================
        Console.WriteLine("===== TEST 1: AIRPORTS =====");

        Airport slc = new Airport(
            "SLC",
            "Salt Lake City International Airport",
            "Salt Lake City"
        );

        Airport den = new Airport(
            "DEN",
            "Denver International Airport",
            "Denver"
        );

        Console.WriteLine(slc.GetDisplayString());
        Console.WriteLine(den.GetDisplayString());


        // ========================================
        // TEST 2: PASSENGERS
        // ========================================
        Console.WriteLine("\n===== TEST 2: PASSENGERS =====");

        Passenger passenger1 = new Passenger(
            "PAS001",
            "John Smith",
            "john@example.com"
        );

        Passenger passenger2 = new Passenger(
            "PAS002",
            "Jane Doe",
            "jane@example.com"
        );

        Console.WriteLine(passenger1.GetDisplayString());
        Console.WriteLine(passenger2.GetDisplayString());


        // ========================================
        // TEST 3: SEATS
        // ========================================
        Console.WriteLine("\n===== TEST 3: SEATS =====");

        Seat seat1 = new Seat("1A");
        Seat seat2 = new Seat("1B");
        Seat seat3 = new Seat("1C");

        Console.WriteLine($"Seat {seat1.GetSeatNumber()} available: {seat1.IsAvailable()}");

        bool firstReservation = seat1.Reserve();
        Console.WriteLine($"First reservation successful: {firstReservation}");
        Console.WriteLine($"Seat available after booking: {seat1.IsAvailable()}");

        bool secondReservation = seat1.Reserve();
        Console.WriteLine($"Second reservation successful: {secondReservation}");

        seat1.Release();
        Console.WriteLine($"Seat available after release: {seat1.IsAvailable()}");


        // ========================================
        // TEST 4: FLIGHTS
        // ========================================
        Console.WriteLine("\n===== TEST 4: FLIGHTS =====");

        Flight flight1 = new Flight(
            "SK101",
            slc,
            den,
            new DateTime(2026, 12, 15, 8, 30, 0),
            299.00m
        );

        Flight flight2 = new Flight(
            "SK205",
            den,
            slc,
            new DateTime(2026, 12, 20, 14, 45, 0),
            249.00m
        );

        Console.WriteLine(flight1.GetDisplayString());
        Console.WriteLine(flight2.GetDisplayString());

        Console.WriteLine($"Flight 1 base price: ${flight1.GetBasePrice():F2}");

        // Seat collection tests will be added once
        // Flight initializes its list of seats.


        // ========================================
        // TEST 5: TICKET INHERITANCE
        // ========================================
        Console.WriteLine("\n===== TEST 5: TICKETS =====");

        List<Ticket> tickets = new List<Ticket>
        {
            new EconomyTicket(flight1.GetBasePrice()),
            new BuisnessTicket(flight1.GetBasePrice()),
            new FirstClassTicket(flight1.GetBasePrice())
        };

        foreach (Ticket ticket in tickets)
        {
            Console.WriteLine(
                $"Type: {ticket.GetTicketType()} | " +
                $"Price: ${ticket.CalculatePrice():F2} | " +
                $"Baggage Allowance: {ticket.GetBaggageAllowance()} bags"
            );
        }


        // ========================================
        // TEST 6: POLYMORPHISM
        // ========================================
        Console.WriteLine("\n===== TEST 6: POLYMORPHISM =====");

        foreach (Ticket ticket in tickets)
        {
            Console.WriteLine(
                $"{ticket.GetType().Name} overrides CalculatePrice(): " +
                $"${ticket.CalculatePrice():F2}"
            );
        }


        // ========================================
        // FINISHED
        // ========================================
        Console.WriteLine("\n===== TESTING COMPLETE =====");
        Console.WriteLine("Press Enter to exit...");
        Console.ReadLine();
    }
}