using eco_back.Models;

namespace eco_back.Repositories.Interfaces
{
    public interface ITitularRepository
    {
        Task<Titular> GetByCpfAsync(string cpf);
        Task<IEnumerable<Titular>> GetAllAsync();
        Task AddAsync(Titular titular);
        Task UpdateAsync(Titular titular);
        Task DeleteAsync(string cpf);
    }
}