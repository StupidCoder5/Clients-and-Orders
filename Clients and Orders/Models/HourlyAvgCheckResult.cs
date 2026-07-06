namespace Clients_and_Orders.Models
{
    public class HourlyAvgCheckResult
    {
        public int Hour { get; set; }
        public decimal TotalSum { get; set; }
        public long OrderCount { get; set; }
        public decimal AvgCheck { get; set; }
    }
}
