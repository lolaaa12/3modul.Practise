namespace TicketOrderSystem.Payment
{
    public class TicketDetails
    {
        public string Route { get; set; }
        public decimal Price { get; set; }

        public TicketDetails(string route, decimal price)
        {
            Route = route;
            Price = price;
        }
    }
}
