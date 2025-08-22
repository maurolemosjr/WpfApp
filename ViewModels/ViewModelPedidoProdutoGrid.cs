using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp.Models;

namespace WpfApp.ViewModels
{
    public class ViewModelPedidoProdutoGrid
    {


        [Description("Pedido Id")]
        public int PedidoId { get; set; }

        [Description("Produto Id")]
        public int ProdutoId { get; set; }

        [Description("Nome do Produto")]
        public string NomeProduto { get; set; }

        [Description("Qtde")]
        public decimal Quantidade { get; set; }
        [Description("Valor Unitário")]
        public decimal Valor_Unitario { get; set; }

        [Description("Valor Total")]
        public decimal Valor_Total { get; set; }

    }
}
