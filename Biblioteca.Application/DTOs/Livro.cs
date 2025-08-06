// Biblioteca.Application/DTOs/LivroDto.cs
namespace Biblioteca.Application.DTOs
{
    public class LivroDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int QuantidadeTotal { get; set; }
        public int QuantidadeDisponivel { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; }
    }
}

// Biblioteca.Application/DTOs/CreateLivroDto.cs
namespace Biblioteca.Application.DTOs
{
    public class CreateLivroDto
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int QuantidadeTotal { get; set; }
        public int CategoriaId { get; set; }
    }
}

// Biblioteca.Application/DTOs/UpdateLivroDto.cs
namespace Biblioteca.Application.DTOs
{
    public class UpdateLivroDto : CreateLivroDto
    {
        public int Id { get; set; }
    }
}