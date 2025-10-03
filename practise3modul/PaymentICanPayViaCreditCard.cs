namespace TicketOrderSystem.Payment
{
    public interface ICanPayViaCreditCard
    {
        void PayWithCard(decimal amount);
    }
}
