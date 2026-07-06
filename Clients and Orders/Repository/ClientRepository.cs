using Clients_and_Orders.Data;
using Clients_and_Orders.Models;
using Microsoft.EntityFrameworkCore;

namespace Clients_and_Orders.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _db;

        public ClientRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Client>> GetAllAsync(string? surname, string? name, DateOnly? dateOfBirth, int page, int pageSize)
        {
            var query = _db.Clients.AsQueryable();

            if (!string.IsNullOrEmpty(surname))
            {
                query = query.Where(c => c.Surname.Contains(surname));
            }

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(c => c.Name.Contains(name));
            }

            if (dateOfBirth.HasValue)
            {
                query = query.Where(c => c.DateOfBirth == dateOfBirth.Value);
            }

            return await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Client?> GetByIdAsync(int id)
        {
            return await _db.Clients.FindAsync(id);
        }

        public async Task CreateAsync(Client client)
        {
            _db.Clients.Add(client);
            await _db.SaveChangesAsync();

        }

        public async Task UpdateAsync(Client client)
        {
            _db.Clients.Update(client);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var client = await _db.Clients.FindAsync(id);
            if (client != null)
            {
                _db.Remove(client);
                await _db.SaveChangesAsync();
            }
        }
    }
}

