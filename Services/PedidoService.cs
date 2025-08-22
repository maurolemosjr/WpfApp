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
     
        public PedidoService() { }


        // Lista Geral de Pedidos
        public List<ViewModelPedidoGrid> ObterListaPedidosGeral()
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
            return listaPedidos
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

        // Salva Pedido PedidosProdutos.json
        public bool SalvarPedido(ref string erroMessage, ViewModelPedidoGrid Pedido)
        {
            bool passa = true;

            // Validação Basica de Pedido ID
            if (Pedido == null)
            {
                erroMessage += "Pedido Id Inválido " + Environment.NewLine;
                passa = false;
            }
            ;

            // Validação Basica de Produto ID
            if (Pedido.PessoaId == -1)
            {
                erroMessage += "Produto Id Inválido " + Environment.NewLine;
                passa = false;
            }
            ;

            if (!passa)
            {
                return passa;
            }
            ;

            try
            {
                List<ViewModelPedidoGrid> listaPedidos = ObterListaPedidosGeral();

                // Cria a o Registro e transfere os dados 
                ViewModelPedidoGrid pedido = new ViewModelPedidoGrid();
                pedido.Id = Pedido.Id;
                pedido.PessoaId = Pedido.PessoaId;
                pedido.DataVenda = Pedido.DataVenda;
                pedido.Status = Pedido.Status;
                pedido.FormaPagamento = Pedido.FormaPagamento;
                pedido.ValorTotal = Pedido.ValorTotal;

                // Adiciona o Registro a Lista
                listaPedidos.Add(pedido);              


                string json = JsonSerializer.Serialize(listaPedidos, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CaminhoFileJsonPedido, json);
                return true;
            }
            catch
            {
                erroMessage += "Erro ao Salvar Json " + Environment.NewLine;
                return false;
            }

        }

        // Salva PedidoProduto PedidosProdutos.json
        public bool SalvarPedidosProdutosItem(ref string erroMessage, int PedidoId = -1, int ProdutoId = -1, decimal Quantidade = 0, decimal ValorUnitario = 0, decimal ValorTotal = 0 )
        {
            bool passa = true;            

            // Validação Basica de Pedido ID
            if (PedidoId  == -1)
            {
                erroMessage += "Pedido Id Inválido " + Environment.NewLine;
                passa = false;
            };

            // Validação Basica de Produto ID
            if (ProdutoId == -1)
            {
                erroMessage += "Produto Id Inválido " + Environment.NewLine;
                passa = false;
            };

            if (!passa)
            {
                return passa;
            }
            ;

            try
            {                
                List<ViewModelPedidoProdutoGrid> listaPedidosProdutos = ObterPedidoProdutosPorPedidoId(PedidoId).ToList();

                // Cria a o Registro e transfere os dados 
                ViewModelPedidoProdutoGrid pedidoProduto = new ViewModelPedidoProdutoGrid();
                pedidoProduto.ProdutoId = ProdutoId;
                pedidoProduto.PedidoId = PedidoId;
                pedidoProduto.Quantidade = Quantidade;
                pedidoProduto.Valor_Unitario = ValorUnitario;
                pedidoProduto.Valor_Total = ValorTotal;

                // Adiciona o Registro a Lista
                listaPedidosProdutos.Add(pedidoProduto);

                decimal valorTotal = 0;

                foreach (var produtoTotaliza in listaPedidosProdutos)
                {
                    valorTotal += produtoTotaliza.Valor_Total;
                }

                string json = JsonSerializer.Serialize(listaPedidosProdutos, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CaminhoFileJsonPedidoProduto, json);
                return true;              
            }
            catch
            {
                erroMessage += "Erro ao Salvar Json " + Environment.NewLine;
                return false;
            }            
            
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

