class BoardingPassPrinter
{
    public void Print(Reservation reservation)
    {
        if (reservation.IsCancelled())
        {
            Console.WriteLine("Cannot print a cancelled reservation");
            return;
        }

        Passenger passenger = reservation.GetPassenger();
        Flight flight = reservation.GetFlight();
        Seat seat = reservation.GetSeat();
        Ticket ticket = reservation.GetTicket();

        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════════════╗");
        Console.WriteLine("║              SKYLINE AIRLINES                ║");
        Console.WriteLine("║                BOARDING PASS                 ║");
        Console.WriteLine("╠══════════════════════════════════════════════╣");

        Console.ResetColor();

        PrintField("PASSENGER", passenger.GetName());
        PrintField("FLIGHT", flight.GetFlightNumber());
        PrintField("FROM", flight.GetOrigin().GetCode());
        PrintField("TO", flight.GetDestination().GetCode());

        PrintField("DATE", flight.GetDepartureTime().ToString("MMM dd, yyyy"));

        PrintField("DEPARTURE", flight.GetDepartureTime().ToString("hh:mm tt"));

        PrintField("SEAT", seat.GetSeatNumber());
        PrintField("CLASS", ticket.GetTicketType());

        PrintField("CONFIRMATION",reservation.GetConfirmationCode());

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╠══════════════════════════════════════════════╣");
        Console.ResetColor();

        PrintField("TOTAL PAID", $"${ticket.CalculatePrice():F2}");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╚══════════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine();
    }

    private void PrintField(string label, string value)
    {
        string content = $"  {label,-15} {value}";
        if (content.Length > 44)
        {
            content = content.Substring(0, 44);
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("║");

        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(content.PadRight(46));

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("║");

        Console.ResetColor();
    }
}