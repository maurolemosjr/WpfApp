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
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp.Models;
using WpfApp.Services;
using WpfApp.ViewModels;

namespace WpfApp.Views
{
    /// <summary>
    /// Interaction logic for CadPedidoProduto.xaml
    /// </summary>
    public partial class CadPedidoProduto : Window
    {
        
        public ProdutoService produtoService { get; set; }
        private CadPedido _windowPedido;
        public CadPedidoProduto(CadPedido windowPedido)
        {            
            // Utiliza o servico Produto
            produtoService = new ProdutoService();
            _windowPedido = windowPedido;

            InitializeComponent();

            // Limpa os Campos
            LimparCampos();
            // Carrega os Produtos na Grid
            CarregarGrid();
        }

        private void LimparCampos()
        {
            txtProdutoFiltro.Text = "";
            txtQtde.Text = "";
        }
        private void Calcular(ViewModelProdutoGrid produto)
        {            
            if (decimal.TryParse(txtQtde.Text, out decimal valor1))
            {
                lblTotal.Content = (valor1 * produto.Valor).ToString("F2");        

            }
        }

        private void CarregarGrid()
        {
            // Pesquisa Por Iniciais do Nome
            DataGridListaProdutos.Columns.Clear();
            DataGridListaProdutos.ItemsSource = produtoService.ObterListaProdutos().Where(p => p.Nome.StartsWith(txtProdutoFiltro.Text));
            DataGridListaProdutos.IsReadOnly = true;
        }       

        private void btnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            CarregarGrid();
        }

        private void DataGridListaProdutos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataGridListaProdutos.SelectedItem is ViewModelProdutoGrid produtoSelecionado)
            {
                Calcular(produtoSelecionado);
            }
                
        }

        private void txtQtde_TextChanged(object sender, TextChangedEventArgs e)
        {
            // pega o item Produto selecionado da Grid de Produtos
            var selectedItem = DataGridListaProdutos.SelectedItem;
            // Se existir o item
            if (selectedItem != null)
            {
                var produto = (ViewModelProdutoGrid)selectedItem;
                Calcular(produto);
            }
            
        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            // pega o item Produto selecionado da Grid de Produtos
            var selectedItem = DataGridListaProdutos.SelectedItem;
            // Se existir o item
            if (selectedItem != null)
            {
                var produto = (ViewModelProdutoGrid)selectedItem;
                Calcular(produto);
                
                string erroMessage = "";
                // Salvar Produto no Pedido
               bool salvar = _windowPedido.pedidoService.SalvarPedidosProdutosItem(ref erroMessage, Convert.ToInt32(_windowPedido.txtPedidoId.Text),
                    produto.Id, Convert.ToDecimal(txtQtde.Text), produto.Valor, Convert.ToDecimal(lblTotal.Content));
                if (salvar) {
                    _windowPedido.CarregarPedido(Convert.ToInt32(_windowPedido.txtPedidoId.Text));
                    MessageBox.Show("Item Incluído com sucesso no Pedido");
                }
                else
                {
                    
                    MessageBox.Show("Erro ao Incluir Produto no Pedido.", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                
            }
            this.Close();   

        }
    }
}
