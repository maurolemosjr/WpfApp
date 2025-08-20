using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp.ViewModels
{
    public class ViewModelPessoaGrid
    {
        
        public int Id { get; set; }        
        public string Nome { get; set; }        
        public string Cpf { get; set; }

        public string Endereco { get; set; }
    }
}
