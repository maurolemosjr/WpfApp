using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp.Models
{
    public class Pessoa
    {
        [Required(ErrorMessage = "ID é obrigatório.")]
        public int Id { get; private set; }

        [Required(ErrorMessage = "O Nome é obrigatório.")]
        public string Nome { get; private set; }

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        public string Cpf { get; private set; }
        public string Endereco { get; private set; }

    }
}
