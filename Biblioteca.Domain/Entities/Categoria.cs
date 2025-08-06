using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }

        protected Categoria() { }
        public Categoria(string nome)
        {
            Nome = nome;
        }
    }
}
