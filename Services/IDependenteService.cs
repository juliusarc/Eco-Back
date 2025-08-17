using eco_back.Models;

namespace eco_back.Services
{
    public interface IDependenteService
    {
        Task<Dependente> ObterPorCpfAsync(string cpf);
        Task<IEnumerable<Dependente>> ListarPorTitularAsync(string cpfTitular);
        Task CriarAsync(Dependente dependente);
        Task AtualizarAsync(Dependente dependente);
        Task ExcluirAsync(string cpf);
    }

}
