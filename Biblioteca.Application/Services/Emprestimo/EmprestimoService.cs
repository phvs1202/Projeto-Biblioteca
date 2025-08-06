using Biblioteca.Application.DTOs;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Enums;
using Biblioteca.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Biblioteca.Application.Services
{
    public class EmprestimoService : IEmprestimoService
    {
        private readonly IEmprestimoRepository _emprestimoRepo;
        private readonly ILivroRepository _livroRepo;

        public EmprestimoService(
            IEmprestimoRepository emprestimoRepo,
            ILivroRepository livroRepo)
        {
            _emprestimoRepo = emprestimoRepo;
            _livroRepo = livroRepo;
        }

        public async Task<EmprestimoDto> CreateAsync(CreateEmprestimoDto dto)
        {
            // Verifica existência de livro e disponibilidade
            var livro = await _livroRepo.GetByIdAsync(dto.LivroId)
                ?? throw new KeyNotFoundException("Livro não encontrado");

            if (livro.QuantidadeDisponivel <= 0)
                throw new InvalidOperationException("Não há cópias disponíveis");

            // Ajusta estoque e persiste
            livro.Emprestar();
            await _livroRepo.UpdateAsync(livro);

            // Cria o empréstimo
            var emprestimo = new Emprestimo(dto.UsuarioId, dto.LivroId, DateTime.Now);
            await _emprestimoRepo.AddAsync(emprestimo);

            return await MapToDtoAsync(emprestimo);
        }

        public async Task<EmprestimoDto> ReturnAsync(ReturnEmprestimoDto dto)
        {
            // Carrega empréstimo
            var emprestimo = await _emprestimoRepo.GetByIdAsync(dto.EmprestimoId)
                ?? throw new KeyNotFoundException("Empréstimo não encontrado");

            if (emprestimo.DataDevolucao.HasValue)
                throw new InvalidOperationException("Empréstimo já devolvido");

            // Marca devolução no domínio
            emprestimo.RegistrarDevolucao(dto.DataDevolucao);
            await _emprestimoRepo.UpdateAsync(emprestimo);

            // Atualiza estoque do livro
            var livro = await _livroRepo.GetByIdAsync(emprestimo.LivroId);
            livro.Devolver();
            await _livroRepo.UpdateAsync(livro);

            return await MapToDtoAsync(emprestimo);
        }

        public async Task<IReadOnlyList<EmprestimoDto>> GetAllAsync()
        {
            var list = await _emprestimoRepo.GetAllAsync();
            return await Task.WhenAll(list.Select(MapToDtoAsync));
        }

        public async Task<EmprestimoDto> GetByIdAsync(int id)
        {
            var emprestimo = await _emprestimoRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Empréstimo não encontrado");
            return await MapToDtoAsync(emprestimo);
        }

        public async Task<IReadOnlyList<EmprestimoDto>> GetByUsuarioAsync(int usuarioId)
        {
            var list = await _emprestimoRepo.GetByUsuarioAsync(usuarioId);
            return await Task.WhenAll(list.Select(MapToDtoAsync));
        }

        public async Task<IReadOnlyList<EmprestimoDto>> GetAtrasadosAsync()
        {
            var list = await _emprestimoRepo.GetAtrasadosAsync();
            return await Task.WhenAll(list.Select(MapToDtoAsync));
        }

        private async Task<EmprestimoDto> MapToDtoAsync(Emprestimo e)
        {
            // Presume que os repositórios fornecem as entidades com navegação carregada
            return new EmprestimoDto
            {
                Id = e.Id,
                UsuarioId = e.UsuarioId,
                UsuarioNome = e.Usuario?.Nome,
                LivroId = e.LivroId,
                LivroTitulo = e.Livro?.Titulo,
                DataEmprestimo = e.DataEmprestimo,
                DataPrevistaDevolucao = e.DataPrevistaDevolucao,
                DataDevolucao = e.DataDevolucao,
                Status = e.Status
            };
        }
    }
}