public class Flight
{
    private string _flightNumber;
    private Airport _origin;
    private Airport _destination;
    private DateTime _departureTime;
    private decimal _basePrice;
    private List<Seat> _seats;

    public Flight(string flightNumber, Airport origin, Airport destination, DateTime departureTime, decimal basePrice)
    {
        _flightNumber = flightNumber;
        _origin = origin;
        _destination = destination;
        _departureTime = departureTime;
        _basePrice = basePrice;
        _seats = new List<Seat>();

        for (int row = 1; row <= 10; row++)
        {
            for (char column = 'A'; column <= 'F'; column++)
            {
                _seats.Add(new Seat($"{row}{column}"));
            }
        }
    }


    public List<Seat> GetAvailableSeats()
    {
        List<Seat> availableSeats = new List<Seat>();

        foreach(Seat seat in _seats)
        {
            if (seat.IsAvailable())
            {
                availableSeats.Add(seat);
            }
        }
        
        return availableSeats;
    }

    public Seat GetSeat(string seatNumber)
    {
        foreach (Seat seat in _seats)
        {
            if (seat.GetSeatNumber() == seatNumber)
            {
                return seat;
            }
        }
        return null; // If the seat is not found 
    }

    public string GetDisplayString()
    {
        return $"Flight: {_flightNumber} | " +
           $"From: {_origin.GetCode()} | " +
           $"To: {_destination.GetCode()} | " +
           $"Departure: {_departureTime:MM/dd/yyyy hh:mm tt} | " +
           $"Price: ${_basePrice:F2}";
    }

    public decimal GetBasePrice()
    {
        return _basePrice;
    }


    public string GetFlightNumber()
    {
        return _flightNumber;
    }

    public Airport GetOrigin()
    {
        return _origin;
    }

    public Airport GetDestination()
    {
        return _destination;
    }

    public DateTime GetDepartureTime()
    {
        return _departureTime;
    }
}