using TicketOrderSystem.Payment;

class Program
{
    static void Main(string[] args)
    {
        // Детали билета
        var ticket = new TicketDetails("Astana → Almaty", 15000m);

        // Выбираем модель оплаты
        var paymentModel = new PaymentModel(ticket);

        // Пример оплаты через терминал
        ICanOperateWithCash posPayment = new PosTerminalPayment();
        paymentModel.ProcessPayment(posPayment);

        // Пример оплаты через онлайн
        ICanPayViaCreditCard onlinePayment = new OnlinePayment(new BankGateway());
        paymentModel.ProcessCreditCardPayment(onlinePayment);

        Console.WriteLine("Покупка завершена.");
    }
}
