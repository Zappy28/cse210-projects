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
        
    }

    public string GetConfirmationCode()
    {
        return _confirmationCode;
    }

    public string GetDisplayString()
    {
        return $"{_passenger} - {_confirmationCode} " +
               $"{_flight}"+
               $"{_seat}: {_ticket}"+
               $"{_isCancelled}";
    }

}