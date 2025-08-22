using System;
using System.Collections.Generic;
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
using WpfApp.Models;
using WpfApp.Models.Enums;
using WpfApp.Services;
using WpfApp.ViewModels;

namespace WpfApp.Views
{
    /// <summary>
    /// Interaction logic for CadPedido.xaml
    /// </summary>
    public partial class CadPedido : Window
    {
        public PessoaService pessoaService { get; set; }
        public PedidoService pedidoService { get; set; }
        public ProdutoService pedidoProdutoService { get; set; }

        public bool NovoPedido { get; set; }

        // Limpar os Controles
        public void LimparCampos()
        {
            txtPedidoId.Text = "";
            txtPessoaId.Text = "";
            lblNomePessoa.Content = "...";
            txtDataVenda.Text = "";
            lblValorTotal.Content = "0,00";

            cmbStatus.ItemsSource = Enum.GetValues(typeof(EStatusPedido));
            cmbStatus.SelectedIndex = (int)EStatusPedido.Pendente;
            cmbFormaPagamento.ItemsSource = Enum.GetValues(typeof(EFormaPagamentoPedido));
            cmbFormaPagamento.SelectedIndex = Convert.ToInt32(EFormaPagamentoPedido.Nenhum);
            
        }

        // Carrega os Dados do Pedido
        public void CarregarPedido(int PedidoId)
        {
            // Limpa os campos;
            LimparCampos();
            // Busca os dados do Pedido pelo ID
            ViewModelPedidoGrid pedido = pedidoService.ObterPedidoPorPedidoId(PedidoId); 
            txtPedidoId.Text = pedido.Id.ToString();
            txtPessoaId.Text = pedido.PessoaId.ToString();
            // Carrega o Nome da Pessoa
            lblNomePessoa.Content = pessoaService.ObterPessoaPorId(pedido.PessoaId).Nome;
            txtDataVenda.Text = pedido.DataVenda;
            lblValorTotal.Content = pedido.ValorTotal.ToString("F2");

            cmbFormaPagamento.SelectedIndex = ((int)pedido.FormaPagamento);
            cmbStatus.SelectedIndex = ((int)pedido.Status);

            
            DataGridListaPedidosProdutos.ItemsSource = pedidoService.ObterPedidoProdutosPorPedidoId(PedidoId);
        }
        public CadPedido(int PessoaId = -1, int PedidoId = -1)
        {
            // Cria os Serviços para Utilização dos Metodos 
            pessoaService = new PessoaService();
            pedidoService = new PedidoService();
            pedidoProdutoService = new ProdutoService();

        InitializeComponent();           

            LimparCampos();


            // Verifica Se foi Passado PedidoId
            if (PedidoId == -1)
            {
                // Seta estado para novo pedido
                NovoPedido = true;

                txtPedidoId.Text = pedidoService.NovoCodigoPedido().ToString();
                txtDataVenda.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");

                // Verifica Se foi Passado PessoaId
                if (PessoaId != -1)
                {
                    ViewModelPessoaGrid pessoa = pessoaService.ObterPessoaPorId(PessoaId);
                    // Se Existir a Pessoa preenche com os Dados nos Controles
                    if (pessoa != null)
                    {
                        txtPessoaId.Text = pessoa.Id.ToString();
                        lblNomePessoa.Content = pessoa.Nome;
                    }
                }
            }
            else 
                { 

                CarregarPedido(PedidoId);            
            }
            
            
        }

       
        private void btnNovoProduto_Click(object sender, RoutedEventArgs e)
        {
            if (!NovoPedido)
            {
                // Cria Window de CadPedidoProduto e passa a Window CadPedido como parametro para ser utilizada dentro da CadPedidoProduto
                CadPedidoProduto CadPedidoProdutoWindow = new CadPedidoProduto(this);
                // Abre a Window como Modal
                CadPedidoProdutoWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("Salve o Pedido Primeiro", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);

            }


        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            // Fecha a tela
            this.Close();
        }

        private void btnEscolherPessoa_Click(object sender, RoutedEventArgs e)
        {
            // Cria Window de SelPessoa e passa a Window CadPedido como parametro para ser utilizada dentro da SelPessoa
            SelPessoa selPessoaWindow = new SelPessoa(this);

            // Abre a Window como Modal
            selPessoaWindow.ShowDialog();
        }

        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            // Salvar o Pedido
            var pedido = new ViewModelPedidoGrid();
            pedido.Id = Convert.ToInt32(txtPedidoId.Text);
            pedido.DataVenda = txtDataVenda.Text;
            pedido.PessoaId = Convert.ToInt32(txtPessoaId.Text);
            pedido.Status = (EStatusPedido)cmbStatus.SelectedIndex;
            pedido.FormaPagamento = (EFormaPagamentoPedido)cmbFormaPagamento.SelectedIndex;
            pedido.ValorTotal = Convert.ToDecimal(lblValorTotal.Content);

            string erroMessage = "";
            bool salvar = pedidoService.SalvarPedido(ref erroMessage,pedido);
            if (salvar)
            {
                MessageBox.Show("Pedido Salvo com Sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }
    }
}
