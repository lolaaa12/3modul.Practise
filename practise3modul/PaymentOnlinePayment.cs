using System;

namespace TicketOrderSystem.Payment
{
    public class OnlinePayment : ICanPayViaCreditCard
    {
        private readonly BankGateway _bankGateway;

        public OnlinePayment(BankGateway bankGateway)
        {
            _bankGateway = bankGateway;
        }

        public void PayWithCard(decimal amount)
        {
            _bankGateway.Process(amount);
            Console.WriteLine($"Оплата онлайн через банковскую карту: {amount} ₸");
        }
    }
}
