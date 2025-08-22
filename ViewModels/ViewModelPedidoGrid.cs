using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp.Models;
using WpfApp.Models.Enums;

namespace WpfApp.ViewModels
{
    public class ViewModelPedidoGrid
    {
        
        public int Id { get;  set; }
        
        public int PessoaId { get;  set; }
        public Pessoa Pessoa { get;  set; }

        public string DataVenda { get; set; } = DateTime.Now.ToString("dd/MM/yyyy");

        public decimal ValorTotal { get;  set; }
        public EFormaPagamentoPedido FormaPagamento { get;  set; } = EFormaPagamentoPedido.Nenhum;

        public EStatusPedido Status { get;  set; } = EStatusPedido.Pendente;

    }
}
