// Biblioteca.Application/DTOs/EmprestimoDto.cs
using Biblioteca.Domain.Enums;

namespace Biblioteca.Application.DTOs
{
    public class EmprestimoDto
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string UsuarioNome { get; set; }
        public int LivroId { get; set; }
        public string LivroTitulo { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataPrevistaDevolucao { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public EmprestimoStatus Status { get; set; }
    }
}

// Biblioteca.Application/DTOs/CreateEmprestimoDto.cs
namespace Biblioteca.Application.DTOs
{
    public class CreateEmprestimoDto
    {
        public int UsuarioId { get; set; }
        public int LivroId { get; set; }
    }
}

// Biblioteca.Application/DTOs/ReturnEmprestimoDto.cs
namespace Biblioteca.Application.DTOs
{
    public class ReturnEmprestimoDto
    {
        public int EmprestimoId { get; set; }
        public DateTime DataDevolucao { get; set; }
    }
}