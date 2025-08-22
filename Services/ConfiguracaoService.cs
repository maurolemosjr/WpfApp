using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp.Services
{
    public class ConfiguracaoService
    {
        // Arquivo de Configuração para informar os Paths dos arquivos json
        public ConfiguracaoService() {
            
            CaminhoFileJsonPedido = @"C:\WpfApp\Data\Pedidos.json";
            CaminhoFileJsonPessoa = @"C:\WpfApp\Data\Pessoas.json";
            CaminhoFileJsonProduto = @"C:\WpfApp\Data\Produtos.json";
            CaminhoFileJsonPedidoProduto = @"C:\WpfApp\Data\PedidosProdutos.json";
            CaminhoFileJsonContador = @"C:\WpfApp\Data\Contadores.json";

        }    
        public string CaminhoFileJsonPessoa { get; private set; }
        public string CaminhoFileJsonPedido { get; private set; }
        public string CaminhoFileJsonProduto { get; private set; }
        public string CaminhoFileJsonPedidoProduto { get; private set; }
        public string CaminhoFileJsonContador { get; private set; }
    }
}
