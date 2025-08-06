using Biblioteca.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Biblioteca.Application.Services
{
    public interface ILivroService
    {
        Task<IReadOnlyList<LivroDto>> GetAllAsync();
        Task<LivroDto> GetByIdAsync(int id);
        Task<LivroDto> CreateAsync(CreateLivroDto dto);
        Task UpdateAsync(UpdateLivroDto dto);
        Task DeleteAsync(int id);
    }
}
