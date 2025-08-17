using eco_back.Models;
using eco_back.Repositories.Interfaces;

namespace eco_back.Services
{
    public class TitularService : ITitularService
    {
        private readonly ITitularRepository _titularRepository;

        public TitularService(ITitularRepository titularRepository)
        {
            _titularRepository = titularRepository;
        }

        public async Task<Titular> ObterPorCpfAsync(string cpf) =>
            await _titularRepository.GetByCpfAsync(cpf);

        public async Task<IEnumerable<Titular>> ListarTodosAsync() =>
            await _titularRepository.GetAllAsync();

        public async Task CriarAsync(Titular titular)
        {
            var existente = await _titularRepository.GetByCpfAsync(titular.CPF);
            if (existente != null)
                throw new Exception("Já existe um titular com esse CPF.");

            await _titularRepository.AddAsync(titular);
        }

        public async Task AtualizarAsync(Titular titular) =>
            await _titularRepository.UpdateAsync(titular);

        public async Task ExcluirAsync(string cpf) =>
            await _titularRepository.DeleteAsync(cpf);
    }

}
