using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Serialization;
using WpfApp.Models;
using WpfApp.Services;
using WpfApp.ViewModels;

namespace WpfApp.Views
{
    /// <summary>
    /// Interaction logic for CadPessoa.xaml
    /// </summary>
    public partial class CadPessoa : Window
    {
        public PessoaService pessoaService { get; set; }
        public PedidoService pedidoService { get; set; }
        public CadPessoa()
        {
            // Cria os Serviços para Utilização dos Metodos 
            pessoaService = new PessoaService();
            pedidoService = new PedidoService();

            InitializeComponent();                      
        }

        private void Button_Click_Pesquisar(object sender, RoutedEventArgs e)
        {
            // Pesquisa Por Iniciais do Nome
            DataGridListaPessoas.Columns.Clear();
            DataGridListaPessoas.ItemsSource = pessoaService.ObterListaPessoas().Where(p => p.Nome.StartsWith(txtNomeFiltro.Text)            
            && p.Cpf.StartsWith(txtCPFFiltro.Text));
            DataGridListaPessoas.IsReadOnly = true;
        }

        private void CarregarGrid()
        {
            // Popula a Lista de Pessoas na DataGrid
            DataGridListaPessoas.Columns.Clear();
            DataGridListaPessoas.ItemsSource = pessoaService.ObterListaPessoas();
        }

        private void CarregaCadastro(ViewModelPessoaGrid pessoaSelecionada)
        {
            // Carrega todos os dados do Registro e Habilita a Aba de Cadastro da pessoa
            HabilitaDesabilitaCamposCadastro(false);
            txtBlockId.Text = pessoaSelecionada.Id.ToString();
            txtNome.Text = pessoaSelecionada.Nome;
            txtCPF.Text = pessoaSelecionada.Cpf;
            txtEndereco.Text = pessoaSelecionada.Endereco;

            TabControlCadastro.SelectedIndex = 1;
            txtNome.Focus();
         
            DataGridListaPedidos.ItemsSource = pedidoService.ObterListaPedidos(pessoaSelecionada.Id);
            

        }

        private void HabilitaDesabilitaCamposCadastro(bool habilita=true)
        {     
            // Metodo para Habilitar e Desabilitar os Controles de Tela
            txtBlockId.IsEnabled = habilita;
            txtNome.IsEnabled = habilita;
            txtCPF.IsEnabled = habilita;    
            txtEndereco.IsEnabled = habilita;

            // Faz os controles dos botões
            if (habilita)
            {
                btnNovo.IsEnabled = false;
                btnIncluir.IsEnabled = false;
                btnEditar.IsEnabled = false;
                btnSalvar.IsEnabled = true;
                btnExcluir.IsEnabled = false;
                btnNovoPedido.IsEnabled = false;
            }
            else {
                btnNovo.IsEnabled = true;
                btnIncluir.IsEnabled = true;
                btnEditar.IsEnabled = true;
                btnSalvar.IsEnabled = false;
                btnExcluir.IsEnabled = true;
                btnNovoPedido.IsEnabled = true;
            }           

        }

        private void LimparCamposCadastro()
        {
            // Limpa os Campos
            txtNomeFiltro.Text = "";
            txtCPFFiltro.Text = "";
            txtBlockId.Text = "";
            txtNome.Text = "";
            txtCPF.Text = "";
            txtEndereco.Text = "";
        }
        private void FormCadPessoa_Initialized(object sender, EventArgs e)
        {
           // Limpa os Campos e Hibilita os Controles e Carrega
            LimparCamposCadastro();
            HabilitaDesabilitaCamposCadastro(false);
            // Carrega os Registros Existe
            CarregarGrid();
        }

        private void Button_ClickNovo(object sender, RoutedEventArgs e)
        {
            // Seleciona a Aba para Cadastrar a Pessoa e Habilita os controles / Cria o Novo Código da Pessoa
            TabControlCadastro.SelectedIndex = 1;
            HabilitaDesabilitaCamposCadastro();
            txtBlockId.Text = Convert.ToString(pessoaService.NovoCodigoPessoa());

            txtNome.Focus();
        }

  
        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            // Salva a Pessoa no Arquivo
            var pessoaViewModel = new ViewModelPessoaGrid();
            pessoaViewModel.Id = Convert.ToInt32(txtBlockId.Text);
            pessoaViewModel.Nome = txtNome.Text;
            pessoaViewModel.Cpf = txtCPF.Text;
            pessoaViewModel.Endereco = txtEndereco.Text;

            string erroMessage = "";

            if (pessoaService.SalvarPessoa(pessoaViewModel,ref erroMessage))
            {
                HabilitaDesabilitaCamposCadastro(false);
                MessageBox.Show("Cadastro Salvo com sucesso !");
                CarregarGrid();
            }
            else
            {
                MessageBox.Show(erroMessage);
            }
        }

        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            // verifica se exise algum registro na tela para excluir
            if (txtBlockId.Text == "")
            {
                MessageBox.Show("Não existe cadastro para excluir !", "Exclusão", MessageBoxButton.OK,
                                    MessageBoxImage.Error);
                return;
            }

            MessageBoxResult resultado = MessageBox.Show(
                "Deseja realmente excluir este registro?",
                "Confirmação de Exclusão",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            // Verifica a resposta do usuário
            if (resultado == MessageBoxResult.Yes)
            {
                bool excluir = pessoaService.ExcluirPessoa(Convert.ToInt32(txtBlockId.Text));
                if (excluir)
                {
                    TabControlCadastro.SelectedIndex = 1;
                    LimparCamposCadastro();
                    CarregarGrid();
                    MessageBox.Show("Cadastro Excluído com sucesso !", "Exclusão", MessageBoxButton.OK,
                                    MessageBoxImage.Information);
                }                
            }
            else
            {
                // Cancelamento da exclusão
                MessageBox.Show("Operação cancelada.", "Cancelado", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }            
        }

        private void DataGridListaPessoas_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Verifica se há uma linha selecionada
            if (DataGridListaPessoas.SelectedItem is ViewModelPessoaGrid pessoaSelecionada)
            {
                CarregaCadastro(pessoaSelecionada);
            }

        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {            
            // Habilita os Controles para Edição
            HabilitaDesabilitaCamposCadastro();
        }

        private void btnIncluir_Click(object sender, RoutedEventArgs e)
        {
           // Reaproveitamento de código / Executa o metodo do Evento Click do Botão Novo
            btnNovo.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }

        private void btnNovoPedidoTab_Click(object sender, RoutedEventArgs e)
        {
            // Cria Window de Pedido e Abre para Lançar o Pedido
            CadPedido CadPedidoWindow = new CadPedido(Convert.ToInt32(txtBlockId.Text),-1);
            
            CadPedidoWindow.ShowDialog();
            CarregaCadastro((ViewModelPessoaGrid)DataGridListaPessoas.SelectedItem);


        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            // Fecha a Tela
            this.Close();
        }

        private void btnFecharPessoa_Click(object sender, RoutedEventArgs e)
        {
            // Fecha a Tela
            this.Close();
        }

        private void btnFecharPedido_Click(object sender, RoutedEventArgs e)
        {
            // Fecha a Tela
            this.Close();
        }

        private void DataGridListaPedidos_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Verifica se há uma linha selecionada
            if (DataGridListaPedidos.SelectedItem is ViewModelPedidoGrid pedidoSelecionada)
            {
                // Cria Window de Pedido e Abre para Lançar o Pedido
                CadPedido CadPedidoWindow = new CadPedido(-1, pedidoSelecionada.Id);

                CadPedidoWindow.Show();
            }
        }

        private void btnNovoPedido_Click(object sender, RoutedEventArgs e)
        {
            // Reaproveitamento de código / Executa o metodo do Evento Click do Botão Novo Pedido
            btnNovoPedidoTab.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
    }
}
