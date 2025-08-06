using Biblioteca.Application.Services;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Application.DTOs;
using FluentAssertions;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Biblioteca.Tests.Application.Services
{
    public class LivroServiceTests
    {
        private readonly LivroService _service;
        private readonly Mock<ILivroRepository> _repoMock = new();

        public LivroServiceTests()
        {
            _service = new LivroService(_repoMock.Object);
        }

        [Fact]
        public async Task GetAllAsync_RetornaListaDeLivroDto()
        {
            var lista = new List<Livro>
            {
                new Livro("A","B","001",1,1){ Id = 1 },
                new Livro("C","D","002",2,1){ Id = 2 }
            };
            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(lista);

            var result = await _service.GetAllAsync();

            result.Should().HaveCount(2);
            result[0].Titulo.Should().Be("A");
        }

        [Fact]
        public async Task CreateAsync_AdicionaELocalizaPorId()
        {
            var dto = new CreateLivroDto { Titulo = "X", Autor = "Y", ISBN = "Z", QuantidadeTotal = 5, CategoriaId = 1 };
            // Simula que depois de AddAsync, o repo retornará um Livro com Id = 10
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Livro>()))
                     .Callback<Livro>(l => l.Id = 10)
                     .Returns(Task.CompletedTask);
            _repoMock.Setup(r => r.GetByIdAsync(10))
                     .ReturnsAsync(new Livro("X", "Y", "Z", 5, 1) { Id = 10 });

            var created = await _service.CreateAsync(dto);

            created.Id.Should().Be(10);
            created.Titulo.Should().Be("X");
        }
    }
}