using System;

namespace TicketOrderSystem.Payment
{
    public class PaymentModel
    {
        private readonly TicketDetails _ticket;

        public PaymentModel(TicketDetails ticket)
        {
            _ticket = ticket;
        }

        public void ProcessPayment(ICanOperateWithCash payment)
        {
            payment.Pay(_ticket.Price);
        }

        public void ProcessCreditCardPayment(ICanPayViaCreditCard payment)
        {
            payment.PayWithCard(_ticket.Price);
        }
    }
}
