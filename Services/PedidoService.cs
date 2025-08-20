using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using WpfApp.Models;
using WpfApp.ViewModels;

namespace WpfApp.Services
{
    public class PedidoService : ConfiguracaoService   {        
        
       // public const string fileXMLPedidos = @"C:\Users\mauro\source\repos\WebConsultores\TesteBenner\TesteBenner\TesteBenner\Data\Pedidos.json";

        public PedidoService() { }
        
        // Lista todos Registros do Json Pessoas.json
        public List<ViewModelPedidoGrid> ObterListaPedidos(int pessoaId) {                

                List<ViewModelPedidoGrid> listaPedidos;
            listaPedidos = new List<ViewModelPedidoGrid>();

            //  Verifica se o arquivo existe e lê o conteúdo
            if (File.Exists(CaminhoFileJsonPedido))
            {
                string jsonExistente = File.ReadAllText(CaminhoFileJsonPedido);
                if (jsonExistente.Trim() != "")
                {
                    listaPedidos = JsonSerializer.Deserialize<List<ViewModelPedidoGrid>>(jsonExistente) ?? new List<ViewModelPedidoGrid>();
                }
            }
            return listaPedidos.Where(p => p.PessoaId == pessoaId).ToList();              
            
        }

    }
}
