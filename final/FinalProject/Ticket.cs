public abstract class Ticket
{
    protected decimal _basePrice;

    public Ticket(decimal basePrice)
    {
        _basePrice = basePrice;
    }

    public abstract decimal CalculatePrice();

    public abstract int GetBaggageAllowance();

    public abstract string GetTicketType();
}