// Biblioteca.Application/DTOs/UsuarioDto.cs
namespace Biblioteca.Application.DTOs
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
    }
}

// Biblioteca.Application/DTOs/CreateUsuarioDto.cs
namespace Biblioteca.Application.DTOs
{
    public class CreateUsuarioDto
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
    }
}

// Biblioteca.Application/DTOs/UpdateUsuarioDto.cs
namespace Biblioteca.Application.DTOs
{
    public class UpdateUsuarioDto : CreateUsuarioDto
    {
        public int Id { get; set; }
    }
}