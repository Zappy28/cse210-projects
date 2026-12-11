public class Seat
{
    private string _seatNumber;
    private bool _isReserved;

    public Seat(string seatNumber)
    {
        _seatNumber = seatNumber;
        _isReserved = false;
    }

    public bool IsAvailable()
    {
        return !_isReserved;
    }

    public bool Reserve()
    {
        if (_isReserved)
        {
            return false;
        }

        _isReserved = true;
        return true;
    }

    public bool Release()
    {
        _isReserved = false;
        return _isReserved;
    }

    public string GetSeatNumber()
    {
        return _seatNumber;
    }
}