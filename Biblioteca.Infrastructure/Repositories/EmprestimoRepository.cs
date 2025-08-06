using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Enums;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories
{
    public class EmprestimoRepository : IEmprestimoRepository
    {
        private readonly BibliotecaContext _context;

        public EmprestimoRepository(BibliotecaContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Emprestimo emprestimo)
        {
            await _context.Emprestimos.AddAsync(emprestimo);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Emprestimo emprestimo)
        {
            _context.Emprestimos.Update(emprestimo);
            await _context.SaveChangesAsync();
        }

        public async Task<Emprestimo?> GetByIdAsync(int id)
        {
            return await _context.Emprestimos
                .Include(e => e.Livro)
                .Include(e => e.Usuario)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IReadOnlyList<Emprestimo>> GetAllAsync()
        {
            return await _context.Emprestimos
                .Include(e => e.Livro)
                .Include(e => e.Usuario)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Emprestimo>> GetByUsuarioAsync(int usuarioId)
        {
            return await _context.Emprestimos
                .Where(e => e.UsuarioId == usuarioId)
                .Include(e => e.Livro)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<Emprestimo>> GetAtrasadosAsync()
        {
            return await _context.Emprestimos
                .Where(e => e.Status == EmprestimoStatus.Atrasado)
                .Include(e => e.Usuario)
                .Include(e => e.Livro)
                .ToListAsync();
        }
    }
}