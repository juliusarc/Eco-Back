using eco_back.Models;

namespace eco_back.Services
{
    public interface ITitularService
    {
        Task<Titular> ObterPorCpfAsync(string cpf);
        Task<IEnumerable<Titular>> ListarTodosAsync();
        Task CriarAsync(Titular titular);
        Task AtualizarAsync(Titular titular);
        Task ExcluirAsync(string cpf);
    }

}
