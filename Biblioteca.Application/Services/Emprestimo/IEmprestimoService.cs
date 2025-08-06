using Biblioteca.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Application.Services
{
    public interface IEmprestimoService
    {
        Task<IReadOnlyList<EmprestimoDto>> GetAllAsync();
        Task<EmprestimoDto> GetByIdAsync(int id);
        Task<EmprestimoDto> CreateAsync(CreateEmprestimoDto dto);
        Task<EmprestimoDto> ReturnAsync(ReturnEmprestimoDto dto);
        Task<IReadOnlyList<EmprestimoDto>> GetByUsuarioAsync(int usuarioId);
        Task<IReadOnlyList<EmprestimoDto>> GetAtrasadosAsync();
    }
}