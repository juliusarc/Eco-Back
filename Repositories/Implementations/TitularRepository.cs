using eco_back.Infrastructure;
using eco_back.Models;
using eco_back.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace eco_back.Repositories.Implementations
{
    public class TitularRepository : ITitularRepository
    {
        private readonly PlanoSaudeContext _context;

        public TitularRepository(PlanoSaudeContext context)
        {
            _context = context;
        }

        public async Task<Titular> GetByCpfAsync(string cpf) =>
            await _context.Titulares
                .Include(t => t.Dependentes)
                .FirstOrDefaultAsync(t => t.CPF == cpf);

        public async Task<IEnumerable<Titular>> GetAllAsync() =>
            await _context.Titulares.Include(t => t.Dependentes).ToListAsync();

        public async Task AddAsync(Titular titular)
        {
            _context.Titulares.Add(titular);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Titular titular)
        {
            _context.Titulares.Update(titular);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string cpf)
        {
            var titular = await GetByCpfAsync(cpf);
            if (titular != null)
            {
                _context.Titulares.Remove(titular);
                await _context.SaveChangesAsync();
            }
        }
    }

}
