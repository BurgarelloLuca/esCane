using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esCane
{
    internal class Cane
    {
        public string Razza { get; set; }
        public string Nome { get; set; }
        public persona Proprietario { get; set; }
        public Cane(string razza, string nome, persona proprietario)
        {
            Razza = razza;
            Nome = nome;
            Proprietario = proprietario;
        }
        public Cane()
        {
        }


    }
}
