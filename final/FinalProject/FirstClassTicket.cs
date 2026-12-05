public class FirstClassTicket : Ticket
{
    public FirstClassTicket(decimal basePrice) : base(basePrice)
    {
    }

    public override decimal CalculatePrice()
    {
        return _basePrice * 2.50m;
    }

    public override int GetBaggageAllowance()
    {
        return 3;
    }

    public override string GetTicketType()
    {
        return "First Class";
    }
}