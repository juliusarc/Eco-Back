using eco_back.Models;

namespace eco_back.Repositories.Interfaces
{
    public interface IDependenteRepository
    {
        Task AddAsync(Dependente dependente);
        Task DeleteAsync(string cpf);
        Task<Dependente> GetByCpfAsync(string cpf);
        Task<IEnumerable<Dependente>> GetByTitularCpfAsync(string cpfTitular);
        Task UpdateAsync(Dependente dependente);
    }
}
