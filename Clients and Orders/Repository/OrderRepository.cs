using Clients_and_Orders.Data;
using Clients_and_Orders.Models;
using Microsoft.EntityFrameworkCore;

namespace Clients_and_Orders.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _db;

        public OrderRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Order>> GetAllAsync(DateTime? date, OrderStatus? status, int? clientId, int? sum, int page, int pageSize)
        {
            var query = _db.Orders.AsQueryable();

            if (date.HasValue)
                query = query.Where(o => o.Date.Date == date.Value.Date);

            if (status.HasValue)
                query = query.Where(o => o.Status == status.Value);

            if (clientId.HasValue)
                query = query.Where(o => o.ClientId == clientId.Value);

            if (sum.HasValue)
                query = query.Where(o => o.Sum == sum.Value);

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _db.Orders.FindAsync(id);
        }

        public async Task CreateAsync(Order order)
        {
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

        }

        public async Task UpdateAsync(Order order)
        {
            _db.Orders.Update(order);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order != null)
            {
                _db.Remove(order);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<BirthdayOrdersSumResult>> GetBirthdayOrdersSumAsync()
        {
            var connection = _db.Database.GetDbConnection();
            await connection.OpenAsync();

            var result = new List<BirthdayOrdersSumResult>();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM get_birthday_orders_sum()";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new BirthdayOrdersSumResult
                {
                    ClientId = reader.GetInt32(0),
                    Surname = reader.GetString(1),
                    Name = reader.GetString(2),
                    TotalSum = reader.GetDecimal(3)
                });
            }

            return result;
        }

        public async Task<List<HourlyAvgCheckResult>> GetHourlyAvgCheckAsync()
        {
            var connection = _db.Database.GetDbConnection();
            await connection.OpenAsync();

            var result = new List<HourlyAvgCheckResult>();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM get_avg_check_by_hour()";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(new HourlyAvgCheckResult
                {
                    Hour = reader.GetInt32(0),
                    TotalSum = reader.GetDecimal(1),
                    OrderCount = reader.GetInt64(2),
                    AvgCheck = reader.GetDecimal(3)
                });
            }

            return result;
        }

    }
}
