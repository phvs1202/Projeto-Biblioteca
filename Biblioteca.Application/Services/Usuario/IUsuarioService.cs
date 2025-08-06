using Biblioteca.Application.DTOs;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;          
using System.Linq;


namespace Biblioteca.Application.Services
{
    public interface IUsuarioService
    {
        Task<IReadOnlyList<UsuarioDto>> GetAllAsync();
        Task<UsuarioDto> GetByIdAsync(int id);
        Task<UsuarioDto> CreateAsync(CreateUsuarioDto dto);
        Task UpdateAsync(UpdateUsuarioDto dto);
        Task DeleteAsync(int id);
    }
}
