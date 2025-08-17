using eco_back.Infrastructure;
using eco_back.Models;
using eco_back.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eco_back.Repositories.Implementations
{
    public class DependenteRepository : IDependenteRepository
    {
        private readonly PlanoSaudeContext _context;

        public DependenteRepository(PlanoSaudeContext context)
        {
            _context = context;
        }

        public async Task<Dependente> GetByCpfAsync(string cpf) =>
            await _context.Dependentes.FirstOrDefaultAsync(d => d.CPF == cpf);

        public async Task<IEnumerable<Dependente>> GetByTitularCpfAsync(string cpfTitular) =>
            await _context.Dependentes.Where(d => d.CPFTitular == cpfTitular).ToListAsync();

        public async Task AddAsync(Dependente dependente)
        {
            _context.Dependentes.Add(dependente);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Dependente dependente)
        {
            _context.Dependentes.Update(dependente);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string cpf)
        {
            var dependente = await GetByCpfAsync(cpf);
            if (dependente != null)
            {
                _context.Dependentes.Remove(dependente);
                await _context.SaveChangesAsync();
            }
        }
    }


}
