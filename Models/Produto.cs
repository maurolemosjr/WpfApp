using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp.Models
{
    public class Produto
    {
        [Required(ErrorMessage = "ID é obrigatório.")]
        public int Id { get; private set; }

        [Required(ErrorMessage = "O Nome do Produto é obrigatório.")]
        public string Nome { get; private set; }

        [Required(ErrorMessage = "O Código é obrigatório.")]
        public string Codigo { get; private set; }
        public decimal Valor { get; private set; }

    }
}
