public class EconomyTicket : Ticket
{
    public EconomyTicket(decimal basePrice) : base(basePrice)
    {
    }

    public override decimal CalculatePrice()
    {
        return _basePrice;
    }

    public override int GetBaggageAllowance()
    {
        return 1;
    }

    public override string GetTicketType()
    {
        return "Economy";
    }
}