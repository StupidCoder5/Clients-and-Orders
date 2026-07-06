using Clients_and_Orders.Models;

namespace Clients_and_Orders.Repository
{
    public interface IClientRepository
    {
        Task<List<Client>> GetAllAsync(string? surname, string? name, DateOnly? dateOfBirth, int page, int pageSize);
        Task<Client?> GetByIdAsync(int id);
        Task CreateAsync(Client client);
        Task UpdateAsync(Client client);
        Task DeleteAsync(int id);
    }
}
