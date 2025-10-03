namespace TicketOrderSystem.Payment
{
    public class PaymentDetails
    {
        public decimal Amount { get; set; }

        public PaymentDetails(decimal amount)
        {
            Amount = amount;
        }
    }
}

