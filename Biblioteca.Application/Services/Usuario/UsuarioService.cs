using Biblioteca.Application.DTOs;     
using Biblioteca.Domain.Interfaces;     
using Biblioteca.Domain.Entities;       
using System.Collections.Generic;       
using System.Threading.Tasks;           
using System.Linq;

namespace Biblioteca.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;
        public UsuarioService(IUsuarioRepository repo) => _repo = repo;

        public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto dto)
        {
            var u = new Usuario(dto.Nome, dto.Email, dto.Telefone);
            await _repo.AddAsync(u);
            return await GetByIdAsync(u.Id);
        }

        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);

        public async Task<IReadOnlyList<UsuarioDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(u => new UsuarioDto
            {
                Id = u.Id,
                Nome = u.Nome,
                Email = u.Email,
                Telefone = u.Telefone
            }).ToList();
        }

        public async Task<UsuarioDto> GetByIdAsync(int id)
        {
            var u = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Usuário não encontrado");
            return new UsuarioDto { Id = u.Id, Nome = u.Nome, Email = u.Email, Telefone = u.Telefone };
        }

        public async Task UpdateAsync(UpdateUsuarioDto dto)
        {
            var u = await _repo.GetByIdAsync(dto.Id)
                ?? throw new KeyNotFoundException("Usuário não encontrado");
            u = new Usuario(dto.Nome, dto.Email, dto.Telefone);
            await _repo.UpdateAsync(u);
        }
    }
}
