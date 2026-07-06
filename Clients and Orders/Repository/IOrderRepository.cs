using Clients_and_Orders.Models;

namespace Clients_and_Orders.Repository
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync(DateTime? date, OrderStatus? status, int? clientId, int? sum, int page, int pageSize);
        Task<Order?> GetByIdAsync(int id);
        Task CreateAsync(Order order);
        Task UpdateAsync(Order order);
        Task DeleteAsync(int id);
        Task<List<BirthdayOrdersSumResult>> GetBirthdayOrdersSumAsync();
        Task<List<HourlyAvgCheckResult>> GetHourlyAvgCheckAsync();
    }
}