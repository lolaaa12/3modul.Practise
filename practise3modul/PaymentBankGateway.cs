using System;

namespace TicketOrderSystem.Payment
{
    public class BankGateway
    {
        public void Process(decimal amount)
        {
            Console.WriteLine($"Обработка транзакции банком: {amount} ₸");
        }
    }
}
