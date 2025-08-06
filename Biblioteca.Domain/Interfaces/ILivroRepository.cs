using System.Collections.Generic;
using System.Threading.Tasks;
using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Interfaces
{
    public interface ILivroRepository
    {
        Task<Livro> GetByIdAsync(int id);
        Task<IReadOnlyList<Livro>> GetAllAsync();
        Task AddAsync(Livro livro);
        Task UpdateAsync(Livro livro);
        Task DeleteAsync(int id);
        Task<IReadOnlyList<Livro>> GetDisponiveisAsync();
    }
}
