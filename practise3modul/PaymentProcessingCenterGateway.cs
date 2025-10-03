using System;

namespace TicketOrderSystem.Payment
{
    public class ProcessingCenterGateway
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Обработка платежа в процессинговом центре: {amount} ₸");
        }
    }
}

