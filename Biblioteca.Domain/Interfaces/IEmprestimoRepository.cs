using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Interfaces
{
    public interface IEmprestimoRepository
    {
        Task<Emprestimo> GetByIdAsync(int id);
        Task<IReadOnlyList<Emprestimo>> GetAllAsync();
        Task<IReadOnlyList<Emprestimo>> GetByUsuarioAsync(int usuarioId);
        Task<IReadOnlyList<Emprestimo>> GetAtrasadosAsync();
        Task AddAsync(Emprestimo emprestimo);
        Task UpdateAsync(Emprestimo emprestimo);
    }
}