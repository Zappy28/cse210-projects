class Reservation
{
    private string _confirmationCode;
    private Passenger _passenger;
    private Flight _flight;
    private Seat _seat;
    private Ticket _ticket;
    private bool _isCancelled;

    public Reservation(string confirmationCode, Passenger passenger, Flight flight, Seat seat, Ticket ticket, bool isCancelled)
    {
        _confirmationCode = confirmationCode;
        _passenger = passenger;
        _flight = flight;
        _seat = seat;
        _ticket = ticket;
        _isCancelled = isCancelled;
    }

    public void Cancel()
    {
        if (_isCancelled)
        {
            return;
        }

        _isCancelled = true;
        _seat.Release();
    }

    public string GetConfirmationCode()
    {
        return _confirmationCode;
    }

    public string GetDisplayString()
    {
        string status = _isCancelled ? "Cancelled" : "Confirmed";

        return $"Confirmation: {_confirmationCode}\n" +
            $"Passenger: {_passenger.GetName()}\n" +
            $"Flight: {_flight.GetFlightNumber()}\n" +
            $"Route: {_flight.GetOrigin().GetCode()} -> " +
            $"{_flight.GetDestination().GetCode()}\n" +
            $"Departure: {_flight.GetDepartureTime():MMM dd, yyyy hh:mm tt}\n" +
            $"Seat: {_seat.GetSeatNumber()}\n" +
            $"Ticket: {_ticket.GetTicketType()}\n" +
            $"Price: ${_ticket.CalculatePrice():F2}\n" +
            $"Status: {status}";
    }

    public Flight GetFlight()
    {
        return _flight;
    }

    public Passenger GetPassenger()
    {
        return _passenger;
    }

    public Seat GetSeat()
    {
        return _seat;
    }

    public Ticket GetTicket()
    {
        return _ticket;
    }

    public bool IsCancelled()
    {
        return _isCancelled;
    }

}