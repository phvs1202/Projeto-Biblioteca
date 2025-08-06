using Biblioteca.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Domain.Entities
{
    public class Emprestimo
    {
        public int Id { get; private set; }
        public int UsuarioId { get; private set; }
        public Usuario Usuario { get; private set; }
        public int LivroId { get; private set; }
        public Livro Livro { get; private set; }
        public DateTime DataEmprestimo { get; private set; }
        public DateTime DataPrevistaDevolucao { get; private set; }
        public DateTime? DataDevolucao { get; private set; }
        public EmprestimoStatus Status { get; private set; }

        /// <summary>
        /// Construtor protegido usado pelo Entity Framework.
        /// </summary>
        protected Emprestimo() { }

        public Emprestimo(int usuarioId, int livroId, DateTime hoje)
        {
            UsuarioId = usuarioId;
            LivroId = livroId;
            DataEmprestimo = hoje;
            DataPrevistaDevolucao = hoje.AddDays(7);
            Status = EmprestimoStatus.Pendente;
        }

        public void RegistrarDevolucao(DateTime dataDevolucao)
        {
            DataDevolucao = dataDevolucao;
            Status = dataDevolucao <= DataPrevistaDevolucao
                ? EmprestimoStatus.Concluido
                : EmprestimoStatus.Atrasado;
        }
    }
}
