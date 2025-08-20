using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp.Models
{
    public class PedidoProduto
    {

        [Required(ErrorMessage = "ID do Pedido é obrigatório.")]
        public int PedidoId { get; private set; }

        public Pedido Pedido { get; private set; }


        [Required(ErrorMessage = "ID do Produto é obrigatório.")]
        public int ProdutoId { get; private set; }

        public Produto Produto { get; private set; }

        public decimal Quantidade { get; private set; }

        public decimal Valor_Unitario { get; private set; }

        public decimal Valor_Total { get; private set; }

    }
}
