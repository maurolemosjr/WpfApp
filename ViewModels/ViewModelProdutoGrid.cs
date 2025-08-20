using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp.ViewModels
{
    public class ViewModelProdutoGrid
    {
        public int Id { get; set; }        
        public string Nome { get; set; }        
        public string Codigo { get; set; }
        public decimal Valor { get; set; }
        
    }
}
