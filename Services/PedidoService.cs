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
            return listaPedidos.Where(p => p.PessoaId == pessoaId)
                .Select(p => new ViewModelPedidoGrid()
                {
                    Id = p.Id,
                    DataVenda = p.DataVenda,
                    FormaPagamento = p.FormaPagamento,  
                    PessoaId = p.PessoaId,
                    ValorTotal = p.ValorTotal,
                    Status = p.Status                    

                }).ToList();
                     
            
        }

        // Lista todos Registros do Json Pessoas.json
        public ViewModelPedidoGrid ObterPedidoPorPedidoId(int PedidoId)
        {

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
            return listaPedidos.Where(p => p.Id == PedidoId).FirstOrDefault();

        }

        // Lista todos Registros do Json PedidosProdutos.json
        public List<ViewModelPedidoProdutoGrid> ObterPedidoProdutosPorPedidoId(int PedidoId)
        {
            ProdutoService produtoService = new ProdutoService();   

            List<ViewModelPedidoProdutoGrid> listaPedidosProdutos;
            listaPedidosProdutos = new List<ViewModelPedidoProdutoGrid>();

            //  Verifica se o arquivo existe e lê o conteúdo
            if (File.Exists(CaminhoFileJsonPedidoProduto))
            {
                string jsonExistente = File.ReadAllText(CaminhoFileJsonPedidoProduto);
                if (jsonExistente.Trim() != "")
                {
                    listaPedidosProdutos = JsonSerializer.Deserialize<List<ViewModelPedidoProdutoGrid>>(jsonExistente) ?? new List<ViewModelPedidoProdutoGrid>();
                }
            }
            return listaPedidosProdutos.Where(p => p.PedidoId == PedidoId)
                .Select(p => new ViewModelPedidoProdutoGrid()
                { 
                    ProdutoId = p.ProdutoId,
                    // Busca o Nome do Produto 
                    NomeProduto = produtoService.ObterListaProdutos().Where(pi => pi.Id == p.ProdutoId).FirstOrDefault().Nome,
                    PedidoId = p.PedidoId,
                    Quantidade = p.Quantidade,
                    Valor_Unitario = p.Valor_Unitario,
                    Valor_Total = p.Valor_Total
                }).ToList();

        }

        // Cria novo código para a Sequencia Pessoa e salva a última sequencia
        public int NovoCodigoPedido()
        {
            ViewModelContadores contadores;

            try
            {
                if (File.Exists(CaminhoFileJsonContador))
                {
                    string jsonExistente = File.ReadAllText(CaminhoFileJsonContador);
                    if (jsonExistente.Trim() != "")
                    {
                        contadores = JsonSerializer.Deserialize<ViewModelContadores>(jsonExistente) ?? new ViewModelContadores();
                    }
                    else
                    {
                        contadores = new ViewModelContadores();
                    }
                    contadores.SequenciaPedido = contadores.SequenciaPedido + 1;

                    string json = JsonSerializer.Serialize(contadores, new JsonSerializerOptions { WriteIndented = true });

                    File.WriteAllText(CaminhoFileJsonContador, json);
                }
                else
                {
                    contadores = new ViewModelContadores();
                }

                return contadores.SequenciaPedido;
            }
            catch
            {
                return -1;
            }

        }


    }
}
