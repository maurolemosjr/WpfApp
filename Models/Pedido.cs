using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp.Models.Enums;

namespace WpfApp.Models
{
    public class Pedido
    {
        [Required(ErrorMessage = "ID é obrigatório.")]
        public int Id { get; private set; }

        [Required(ErrorMessage = "ID da Pessoa é obrigatório.")]
        public int PessoaId { get; private set; }

        public Pessoa Pessoa { get; private set; }

        public DateTime DataVenda { get; private set; }

        public decimal Valor_Total { get; private set; }
        public EFormaPagamentoPedido FormaPagamento { get; private set; } = EFormaPagamentoPedido.Nenhum;

        public EStatusPedido Status { get; private set; } = EStatusPedido.Pendente;

        public virtual ICollection<PedidoProduto> Produtos { get; private set; } = new List<PedidoProduto>();       
        
        

    }
}
