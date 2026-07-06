namespace Clients_and_Orders.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public OrderStatus Status { get; set; }
        public int ClientId { get; set; }
        public Client? Client { get; set; }
        public int Sum { get; set; }
    }
}
