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
            
            CaminhoFileJsonPedido = @"C:\Data\Pedidos.json";
            CaminhoFileJsonPessoa = @"C:\Data\Pessoas.json";
            CaminhoFileJsonProduto = @"C:\Data\Produtos.json";
            CaminhoFileJsonContador = @"C:\Data\Contadores.json";
        }    
        public string CaminhoFileJsonPessoa { get; private set; }
        public string CaminhoFileJsonPedido { get; private set; }
        public string CaminhoFileJsonProduto { get; private set; }
        public string CaminhoFileJsonContador { get; private set; }
    }
}
