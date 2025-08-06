using Biblioteca.Application.DTOs;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Application.Services.Categoria
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _repo;
        public CategoriaService(ICategoriaRepository repo) => _repo = repo;

        public async Task<CategoriaDto> CreateAsync(CreateCategoriaDto dto)
        {
            var c = new Domain.Entities.Categoria(dto.Nome);
            await _repo.AddAsync(c);
            return new CategoriaDto { Id = c.Id, Nome = c.Nome };
        }

        public async Task<IReadOnlyList<CategoriaDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(c => new CategoriaDto { Id = c.Id, Nome = c.Nome }).ToList();
        }

        public async Task<CategoriaDto> GetByIdAsync(int id)
        {
            var c = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Categoria não encontrada");
            return new CategoriaDto { Id = c.Id, Nome = c.Nome };
        }
    }
}
