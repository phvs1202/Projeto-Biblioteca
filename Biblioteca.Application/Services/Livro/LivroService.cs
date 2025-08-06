using Biblioteca.Domain.Interfaces;   
using Biblioteca.Domain.Entities;     
using Biblioteca.Application.DTOs;    
using System.Collections.Generic;     
using System.Linq;                    
using System.Threading.Tasks;         
using System;                         

namespace Biblioteca.Application.Services
{
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _repo;
        public LivroService(ILivroRepository repo) => _repo = repo;

        public async Task<LivroDto> CreateAsync(CreateLivroDto dto)
        {
            var livro = new Livro(dto.Titulo, dto.Autor, dto.ISBN, dto.QuantidadeTotal, dto.CategoriaId);
            await _repo.AddAsync(livro);
            return await GetByIdAsync(livro.Id);
        }

        public async Task DeleteAsync(int id) => await _repo.DeleteAsync(id);

        public async Task<IReadOnlyList<LivroDto>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(l => new LivroDto {
                Id = l.Id,
                Titulo = l.Titulo,
                Autor = l.Autor,
                ISBN = l.ISBN,
                QuantidadeTotal = l.QuantidadeTotal,
                QuantidadeDisponivel = l.QuantidadeDisponivel,
                CategoriaId = l.CategoriaId,
                CategoriaNome = l.Categoria?.Nome
            }).ToList();
        }

        public async Task<LivroDto> GetByIdAsync(int id)
        {
            var l = await _repo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Livro não encontrado");
            return new LivroDto {
                Id = l.Id,
                Titulo = l.Titulo,
                Autor = l.Autor,
                ISBN = l.ISBN,
                QuantidadeTotal = l.QuantidadeTotal,
                QuantidadeDisponivel = l.QuantidadeDisponivel,
                CategoriaId = l.CategoriaId,
                CategoriaNome = l.Categoria?.Nome
            };
        }

        public async Task UpdateAsync(UpdateLivroDto dto)
        {
            var l = await _repo.GetByIdAsync(dto.Id)
                ?? throw new KeyNotFoundException("Livro não encontrado");

            // Regra exemplo: não reduzir abaixo do emprestado
            var emprestados = l.QuantidadeTotal - l.QuantidadeDisponivel;
            if (dto.QuantidadeTotal < emprestados)
                throw new InvalidOperationException("Total inferior ao já emprestado");

            // Atualiza campos
            l = new Livro(dto.Titulo, dto.Autor, dto.ISBN, dto.QuantidadeTotal, dto.CategoriaId);
            await _repo.UpdateAsync(l);
        }
    }
}
