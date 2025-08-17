using eco_back.Models;
using eco_back.Repositories.Interfaces;

namespace eco_back.Services
{
    public class DependenteService : IDependenteService
    {
        private readonly IDependenteRepository _dependenteRepository;
        private readonly ITitularRepository _titularRepository;

        public DependenteService(
            IDependenteRepository dependenteRepository,
            ITitularRepository titularRepository)
        {
            _dependenteRepository = dependenteRepository;
            _titularRepository = titularRepository;
        }

        public async Task<Dependente> ObterPorCpfAsync(string cpf)
        {
            return await _dependenteRepository.GetByCpfAsync(cpf);
        }

        public async Task<IEnumerable<Dependente>> ListarPorTitularAsync(string cpfTitular)
        {
            return await _dependenteRepository.GetByTitularCpfAsync(cpfTitular);
        }

        public async Task CriarAsync(Dependente dependente)
        {
            // Verifica se o titular existe
            var titular = await _titularRepository.GetByCpfAsync(dependente.CPFTitular);
            if (titular == null)
                throw new Exception("Não é possível adicionar dependente: Titular não encontrado.");

            // Verifica duplicidade de CPF
            var existente = await _dependenteRepository.GetByCpfAsync(dependente.CPF);
            if (existente != null)
                throw new Exception("Já existe um dependente com este CPF.");

            await _dependenteRepository.AddAsync(dependente);
        }

        public async Task AtualizarAsync(Dependente dependente)
        {
            var existente = await _dependenteRepository.GetByCpfAsync(dependente.CPF);
            if (existente == null)
                throw new Exception("Dependente não encontrado.");

            await _dependenteRepository.UpdateAsync(dependente);
        }

        public async Task ExcluirAsync(string cpf)
        {
            var dependente = await _dependenteRepository.GetByCpfAsync(cpf);
            if (dependente == null)
                throw new Exception("Dependente não encontrado.");

            await _dependenteRepository.DeleteAsync(cpf);
        }
    }

}
