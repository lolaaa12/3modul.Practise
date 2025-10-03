namespace TicketOrderSystem.Payment
{
    public interface ICanOperateWithCash
    {
        void Pay(decimal amount);
    }
}

