using Biblioteca.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace Biblioteca.Tests.Domain.Entities
{
    public class LivroTests
    {
        [Fact]
        public void Emprestar_DeveReduzirQuantidadeDisponivel()
        {
            var livro = new Livro("Título", "Autor", "ISBN", 3, 1);
            livro.Emprestar();
            livro.QuantidadeDisponivel.Should().Be(2);
        }
    }
}