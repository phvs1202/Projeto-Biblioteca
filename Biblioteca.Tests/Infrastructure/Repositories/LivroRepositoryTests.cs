using Biblioteca.Infrastructure.Data;
using Biblioteca.Infrastructure.Repositories;
using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Threading.Tasks;

namespace Biblioteca.Tests.Infrastructure.Repositories
{
    public class LivroRepositoryTests
    {
        private readonly BibliotecaContext _context;
        private readonly LivroRepository _repo;

        public LivroRepositoryTests()
        {
            var opts = new DbContextOptionsBuilder<BibliotecaContext>()
                .UseInMemoryDatabase(databaseName: nameof(LivroRepositoryTests))
                .Options;
            _context = new BibliotecaContext(opts);
            _repo = new LivroRepository(_context);
        }

        [Fact]
        public async Task AddAsync_DeveInserirLivro()
        {
            var livro = new Livro("T", "A", "99", 1, 1);
            await _repo.AddAsync(livro);

            var fromDb = await _context.Livros.FindAsync(livro.Id);
            Assert.NotNull(fromDb);
        }
    }
}