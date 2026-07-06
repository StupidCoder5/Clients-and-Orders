namespace Clients_and_Orders.Models
{
    public class Client
    {
        public int Id { get; set; }
        public  string Surname { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
