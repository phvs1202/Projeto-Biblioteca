using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Domain.Entities
{
    public class Livro
    {
        public int Id { get; set; }
        public string Titulo { get; private set; }
        public string Autor { get; private set; }
        public string ISBN { get; private set; }
        public int QuantidadeTotal { get; private set; }
        public int QuantidadeDisponivel { get; private set; }

        // Relação opcional com Categoria
        public int CategoriaId { get; private set; }
        public Categoria Categoria { get; private set; }

        // Construtor para EF Core
        protected Livro() { }

        // Construtor para uso na aplicação
        public Livro(string titulo, string autor, string isbn, int quantidadeTotal, int categoriaId)
        {
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
            QuantidadeTotal = quantidadeTotal;
            QuantidadeDisponivel = quantidadeTotal;
            CategoriaId = categoriaId;
        }

        // Métodos de domínio
        public void Emprestar()
        {
            if (QuantidadeDisponivel <= 0)
                throw new InvalidOperationException("Sem cópias disponíveis.");
            QuantidadeDisponivel--;
        }

        public void Devolver()
        {
            if (QuantidadeDisponivel >= QuantidadeTotal)
                throw new InvalidOperationException("Todas as cópias já estão na biblioteca.");
            QuantidadeDisponivel++;
        }
    }
}
