class AirlineSystem
{
    private List<Flight> _flights;
    private List<Passenger> _passengers;
    private List<Reservation> _reservations;

    public AirlineSystem(List<Flight> flights, List<Passenger> passengers, List<Reservation> reservations)
    {
        _flights = flights;
        _passengers = passengers;
        _reservations = reservations;
    }

    public void run()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=========Main Menu=========");
            Console.WriteLine();
            Console.WriteLine("1. Search available Flights");
            Console.WriteLine("2. Book a Flight");
            Console.WriteLine("3. View My Reservation");
            Console.WriteLine("4. Cancel a Reservation");
            Console.WriteLine("5. Print a Boarding pass");
            Console.WriteLine("6. Exit");
            Console.WriteLine();
            Console.Write("Select an Option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SearchFlights();
                    break;
                case "2":
                    BookFlight();
                    break;
                case "3":
                    ViewReservation();
                    break;
                case "4":
                    CancelReservation();
                    break;
                case "5":
                    PrintBoardingPass();
                    break;
                case "6":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please choose again");
                    break;
            }
        }
    }

    public void SearchFlights()
    {
        Console.Clear();

        Console.WriteLine("Enter departure airport code (ex. DEN) ");
        string origin = (Console.ReadLine() ?? "").Trim().ToUpper();

        Console.WriteLine("Enter destination airport code (ex. SLC) ");
        string destination = (Console.ReadLine() ?? "").Trim().ToUpper();

        bool foundFlight = false;

        Console.WriteLine("======Available Flights======");
        foreach (Flight flight in _flights)
        {
            string flightOrigin = flight.GetOrigin().GetCode();
            string flightDestination = flight.GetDestination().GetCode();

            if (flightOrigin == origin && flightDestination == destination)
            {
                Console.WriteLine(flight.GetDisplayString());
                foundFlight = true;
            }
        }
        if (!foundFlight)
        {
            Console.WriteLine("No flights found for this route. ");
        }

        Console.WriteLine("Press enter to return: ");
        Console.ReadLine();
    }

    public void BookFlight()
    {
        Console.Clear();
        Console.WriteLine("=====Book a Flight=====");
        Console.WriteLine();

        foreach (Flight flight in _flights)
        {
            Console.WriteLine(flight.GetDisplayString());
        }

        Console.WriteLine();
        Console.Write("Enter flight number (ex. SK101): ");
        string flightNumber = (Console.ReadLine() ?? "").Trim().ToUpper();

        Flight? selectedFlight = null;

        foreach (Flight flight in _flights)
        {
            if (flight.GetFlightNumber().ToUpper() == flightNumber)
            {
                selectedFlight = flight;
                break;
            }
        }

        if (selectedFlight == null)
        {
            Console.WriteLine("Flight not found. Please try again.");
            return;
        }

        Console.Clear();
        Console.WriteLine("Selected flight:");
        Console.WriteLine(selectedFlight.GetDisplayString());

        Console.WriteLine("=====Select your seat=====");

        SeatMapRenderer renderer = new SeatMapRenderer();
        renderer.DisplaySeatMap(selectedFlight);

        Console.WriteLine("Enter your desired seat (ex. 3A): ");
        string seatNumber = (Console.ReadLine() ?? "").Trim().ToUpper();

        Seat? selectedSeat = selectedFlight.GetSeat(seatNumber);

        if (selectedSeat == null)
        {
            Console.WriteLine("Invalid Seat number.");
            Console.ReadLine();
            return;
        }
        if (!selectedSeat.IsAvailable())
        {
            Console.WriteLine("This seat is already reserved");
            Console.ReadLine();
            return;
        }


        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("\n===== SEAT SELECTED =====");
        Console.WriteLine($"Flight: {selectedFlight.GetFlightNumber()}");
        Console.WriteLine($"Seat: {selectedSeat.GetSeatNumber()}");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Seat is available!");
        Console.ResetColor();
        
        Console.WriteLine("\n=====Select Ticket Class=====");
        Console.WriteLine("1. Economy");
        Console.WriteLine("2. Business");
        Console.WriteLine("3. First Class");

        Console.WriteLine("\nSelect ticket type: ");
        string choice = Console.ReadLine() ?? "";

        Ticket? selectedTicket = null;

        switch (choice)
        {
            case "1":
                selectedTicket = new EconomyTicket(selectedFlight.GetBasePrice());
                break;

            case "2":
                selectedTicket = new BuisnessTicket(selectedFlight.GetBasePrice());
                break;

            case "3":
                selectedTicket = new FirstClassTicket(selectedFlight.GetBasePrice());
                break;

            default:
                Console.WriteLine("Invalid ticket selection.");
                return;
        }


        Console.Clear();
        Console.WriteLine("\n===== TICKET SUMMARY =====");

        Console.WriteLine($"Flight: {selectedFlight.GetFlightNumber()}");
        Console.WriteLine($"Seat: {selectedSeat.GetSeatNumber()}");
        Console.WriteLine($"Class: {selectedTicket.GetTicketType()}");

        Console.WriteLine(
            $"Baggage Allowance: {selectedTicket.GetBaggageAllowance()} bags"
        );

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(
            $"Total Price: ${selectedTicket.CalculatePrice():F2}"
        );
        Console.ResetColor();

        Console.WriteLine("\n=====Passenger Information=====");

        Console.Write("Enter full name: ");
        string name = (Console.ReadLine() ?? "").Trim();

        Console.WriteLine("Enter email address: ");
        string email = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
        {
            Console.WriteLine("Name and email cannot be empty.");
            return;
        }
        
        string passengerId = Guid.NewGuid().ToString("N")[..8].ToUpper();

        Passenger passenger = new Passenger(
            passengerId,
            name,
            email
        );

        Console.WriteLine("\n=====Confirm Booking=====");

        Console.WriteLine($"Passenger: {passenger.GetName()}");
        Console.WriteLine($"Flight: {selectedFlight.GetFlightNumber()}");
        Console.WriteLine($"Seat: {selectedSeat.GetSeatNumber()}");
        Console.WriteLine($"Ticket: {selectedTicket.GetTicketType()}");
        Console.WriteLine($"Total: ${selectedTicket.CalculatePrice():F2}");

        Console.Write("\nConfirm booking? (Y/N): ");
        string confirmation = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (confirmation != "Y")
        {
            Console.WriteLine("Booking cancelled.");
            return;
        }

        if (!selectedSeat.Reserve())
        {
            Console.WriteLine("Sorry, this seat is no longer available.");
            return;
        }

        string confirmationCode = "SK-" + Guid.NewGuid().ToString("N")[..8].ToUpper();

        Reservation reservation = new Reservation(
            confirmationCode,
            passenger,
            selectedFlight,
            selectedSeat,
            selectedTicket,
            false
        );

        _passengers.Add(passenger);
        _reservations.Add(reservation);
        Console.ForegroundColor = ConsoleColor.Green;

        Console.Clear();
        Console.WriteLine("\n=====Booking Confirmed!=====");

        Console.ResetColor();

        Console.WriteLine($"Passenger: {passenger.GetName()}");
        Console.WriteLine($"Confirmation Code: {reservation.GetConfirmationCode()}");
        Console.WriteLine($"Flight: {selectedFlight.GetFlightNumber()}");
        Console.WriteLine($"Seat: {selectedSeat.GetSeatNumber()}");
        Console.WriteLine("\nYour seat has been reserved!");
        Console.WriteLine("Save your confirmation code to access your booking.");

        Console.ReadLine();


    }

    public void ViewReservation()
    {
        Console.Clear();
        Console.WriteLine("\n=====View Reservation=====");
        Console.WriteLine("Enter your confirmation code: ");
        string code = (Console.ReadLine() ?? "").Trim().ToUpper();

        Reservation? foundReservation = null;

        foreach (Reservation reservation in _reservations)
        {
            if (reservation.GetConfirmationCode().ToUpper() == code)
            {
                foundReservation = reservation;
                break;
            }
        }
        if (foundReservation == null)
        {
            Console.WriteLine("\nNo reservation found with that confirmation code.");
            Console.ReadLine();
            return;
        }
        
        Console.Clear();
        Console.WriteLine("\n===== RESERVATION FOUND =====");
        Console.WriteLine(foundReservation.GetDisplayString());

        Console.WriteLine();
        Console.WriteLine("--Press enter to return to home--");
        Console.ReadLine();

    }

    public void CancelReservation()
    {
        Console.Clear();
        Console.WriteLine("=====Cancel Reservation=====");

        Console.Write("\nEnter confirmation code: ");
        string code = (Console.ReadLine() ?? "").Trim().ToUpper();
        Reservation? foundReservation = null;

        foreach (Reservation reservation in _reservations)
        {
            if (reservation.GetConfirmationCode().ToUpper() == code)
            {
                foundReservation = reservation;
                break;
            }
        }
        if (foundReservation == null)
        {
            Console.WriteLine("No reservation found with that code.");
            Console.ReadLine();
            return;
        }

        if (foundReservation.IsCancelled())
        {
            Console.WriteLine("This reservation has already been cancelled.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine("\n=====Reservation Details=====");
        Console.WriteLine(foundReservation.GetDisplayString());

        Console.Write("\nAre you sure you want to cancel? (Y/N): ");
        string choice = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (choice != "Y")
        {
            Console.WriteLine("Cancellation aborted.");
            Console.ReadLine();
            return;
        }

        foundReservation.Cancel();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nReservation successfully cancelled!");
        Console.ResetColor();

        Console.WriteLine("The seat is now available for other passengers.");
        Console.ReadLine();
    }

    public void PrintBoardingPass()
    {
        Console.Clear();
        Console.WriteLine("=====Print Boarding Pass=====");

        Console.Write("\nEnter confirmation code: ");
        string code = (Console.ReadLine() ?? "").Trim().ToUpper();

        Reservation? foundReservation = null;

        foreach (Reservation reservation in _reservations)
        {
            if (reservation.GetConfirmationCode().ToUpper() == code)
            {
                foundReservation = reservation;
                break;
            }
        }
        if (foundReservation == null)
        {
            Console.WriteLine("No reservation found with that confirmation code.");
            Console.ReadLine();
            return;
        }

        if (foundReservation.IsCancelled())
        {
            Console.WriteLine("Cannot print a boarding pass for a cancelled reservation.");
            Console.ReadLine();
            return;
        }

        BoardingPassPrinter printer = new BoardingPassPrinter();

        printer.Print(foundReservation);

        Console.ReadLine();
    }


}