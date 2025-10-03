using System;

namespace TicketOrderSystem.Payment
{
    public class PosTerminalPayment : ICanOperateWithCash
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Оплата наличными через POS-терминал: {amount} ₸");
        }
    }
}
