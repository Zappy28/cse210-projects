public class BuisnessTicket : Ticket
{
    public BuisnessTicket(decimal basePrice) : base(basePrice)
    {
    }

    public override decimal CalculatePrice()
    {
        return _basePrice * 1.75m;
    }

    public override int GetBaggageAllowance()
    {
        return 2;
    }

    public override string GetTicketType()
    {
        return "Buisness Class";
    }
}