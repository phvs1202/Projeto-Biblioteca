// Biblioteca.Application/DTOs/CategoriaDto.cs
namespace Biblioteca.Application.DTOs
{
    public class CategoriaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }
}

// Biblioteca.Application/DTOs/CreateCategoriaDto.cs
namespace Biblioteca.Application.DTOs
{
    public class CreateCategoriaDto
    {
        public string Nome { get; set; }
    }
}