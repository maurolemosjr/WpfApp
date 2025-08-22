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
    public class PessoaService : ConfiguracaoService
    {
        public const string fileXMLPessoas = @"C:\Users\mauro\source\repos\WebConsultores\TesteBenner\TesteBenner\TesteBenner\Data\Pessoas.json";        
        public const string fileXMLContadores = @"C:\Users\mauro\source\repos\WebConsultores\TesteBenner\TesteBenner\TesteBenner\Data\Contadores.json";

        public PessoaService() { }


        public bool ValidarCPF(string cpf)
        {
            // Remove caracteres não numéricos
            cpf = cpf.Replace(".", "").Replace("-", "");

            // Verifica se o CPF tem 11 dígitos
            if (cpf.Length != 11 || !long.TryParse(cpf, out _))
                return false;

            // Verifica se todos os dígitos são iguais (CPF inválido)
            if (new string(cpf[0], cpf.Length) == cpf)
                return false;

            // Calcula o primeiro dígito verificador
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            // Calcula o segundo dígito verificador
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            // Verifica se os dígitos calculados são iguais aos informados
            return cpf[9] - '0' == digito1 && cpf[10] - '0' == digito2;
        }

        // Lista todos Registros do Json Pessoas.json
        public List<ViewModelPessoaGrid> ObterListaPessoas() {                

                List<ViewModelPessoaGrid> listaPessoas;
            listaPessoas = new List<ViewModelPessoaGrid>();

            //  Verifica se o arquivo existe e lê o conteúdo
            if (File.Exists(CaminhoFileJsonPessoa))
            {
                string jsonExistente = File.ReadAllText(CaminhoFileJsonPessoa);
                if (jsonExistente.Trim() != "")
                {
                    listaPessoas = JsonSerializer.Deserialize<List<ViewModelPessoaGrid>>(jsonExistente) ?? new List<ViewModelPessoaGrid>();
                }

            }
            return listaPessoas;          
            
        }

        // Busca a Pessoa Por Id
        public ViewModelPessoaGrid ObterPessoaPorId(int PessoaId)
        {

            ViewModelPessoaGrid Pessoa;
            Pessoa = new ViewModelPessoaGrid();

            Pessoa = ObterListaPessoas().Where(p => p.Id == PessoaId).FirstOrDefault();            

            return Pessoa;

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
                    contadores.SequenciaPessoa = contadores.SequenciaPessoa + 1;                   

                    string json = JsonSerializer.Serialize(contadores, new JsonSerializerOptions { WriteIndented = true });

                    File.WriteAllText(CaminhoFileJsonContador, json);
                }
                else
                {
                    contadores = new ViewModelContadores();
                }

                return contadores.SequenciaPessoa;
            }
            catch
            {
                return -1;
            }         
           
        }

        

        public bool SalvarPessoa(ViewModelPessoaGrid pessoaViewModel,ref string erroMessage, bool editar = false)
        {
            bool passa = true;

            if (((pessoaViewModel.Cpf)=="")||(!ValidarCPF(pessoaViewModel.Cpf)))
            {
                erroMessage += "CPF Inválido "+Environment.NewLine;
                passa = false;
            }
            ;

            if (pessoaViewModel.Nome.Trim() == "")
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
                List<ViewModelPessoaGrid> lista = ObterListaPessoas().Where(p => !p.Id.Equals(pessoaViewModel.Id)).ToList();
                
                lista.Add(pessoaViewModel);

                string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CaminhoFileJsonPessoa, json);
                return true;
            }
            catch 
            {
                erroMessage += "Erro ao Salvar Json " + Environment.NewLine;
                return false;
            }           
        }

        public bool ExcluirPessoa(int IdPessoa)
        {
            try
            {
                List<ViewModelPessoaGrid> lista = ObterListaPessoas().Where(p => !p.Id.Equals(IdPessoa)).ToList();

                string json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CaminhoFileJsonPessoa, json);
                return true;
            }
            catch
            {
                return false;

            }         
        }




    }
}
