namespace Clients_and_Orders.Models
{
    public class BirthdayOrdersSumResult
    {
        public int ClientId { get; set; }
        public string Surname { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal TotalSum { get; set; }
    }
}
