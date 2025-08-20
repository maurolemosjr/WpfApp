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
    public class ProdutoService : ConfiguracaoService
    {
        public ProdutoService() {
        
        
        }       

        // Lista todos Registros do Json Produtos.json
        public List<ViewModelProdutoGrid> ObterListaProdutos() {                

                List<ViewModelProdutoGrid> listaProdutos;
            listaProdutos = new List<ViewModelProdutoGrid>();

            //  Verifica se o arquivo existe e lê o conteúdo
            if (File.Exists(CaminhoFileJsonProduto))
            {
                string jsonExistente = File.ReadAllText(CaminhoFileJsonProduto);
                if (jsonExistente.Trim() != "")
                {
                    listaProdutos = JsonSerializer.Deserialize<List<ViewModelProdutoGrid>>(jsonExistente) ?? new List<ViewModelProdutoGrid>();
                }
            }
            return listaProdutos;                          
        }

        // Cria novo código para a Sequencia Pessoa e salva a última sequencia
        public int NovoCodigoPessoa()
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
                    contadores.SequenciaPoduto = contadores.SequenciaPoduto + 1;                   

                    string json = JsonSerializer.Serialize(contadores, new JsonSerializerOptions { WriteIndented = true });

                    File.WriteAllText(CaminhoFileJsonContador, json);
                }
                else
                {
                    contadores = new ViewModelContadores();
                }

                return contadores.SequenciaPoduto;
            }
            catch
            {
                return -1;
            }         
           
        }

        

        public bool SalvarProduto(ViewModelProdutoGrid produtoViewModel,ref string erroMessage, bool editar = false)
        {
            bool passa = true;            

            if (produtoViewModel.Nome.Trim() == "")
            {
                erroMessage += "Nome Inválido "+Environment.NewLine;
                passa = false;
            }
            ;

            if(!passa)
            {
                return passa;
            };
                
            try
            {                
                // Ignora da Lista o Registro com Id para atualizar o mesmo novamente
                List<ViewModelProdutoGrid> lista = ObterListaProdutos().Where(p => !p.Id.Equals(produtoViewModel.Id)).ToList();
                
                lista.Add(produtoViewModel);

                string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CaminhoFileJsonProduto, json);
                return true;
            }
            catch 
            {
                erroMessage += "Erro ao Salvar Json " + Environment.NewLine;
                return false;
            }           
        }

        public bool ExcluirProduto(int IdProduto)
        {
            try
            {
                List<ViewModelProdutoGrid> lista = ObterListaProdutos().Where(p => !p.Id.Equals(IdProduto)).ToList();

                string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CaminhoFileJsonProduto, json);
                return true;
            }
            catch
            {
                return false;

            }         
        }




    }
}
