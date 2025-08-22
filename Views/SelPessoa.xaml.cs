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
using WpfApp.Services;
using WpfApp.ViewModels;

namespace WpfApp.Views
{
    /// <summary>
    /// Interaction logic for SelPessoa.xaml
    /// </summary>
    public partial class SelPessoa : Window
    {
        private CadPedido _windowPedido;

        public SelPessoa(CadPedido windowPedido)
        {
            // Utiliza a Window CadPedido dentro da Window SelPessoa
            _windowPedido = windowPedido;

            InitializeComponent();            

            // Carrega os registros na DataGrid
            CarregaListaPessoas();
        }

        public void CarregaListaPessoas()
        {
            // Pesquisa Por Iniciais do Nome
            DataGridListaPessoas.Columns.Clear();
            DataGridListaPessoas.ItemsSource = _windowPedido.pessoaService.ObterListaPessoas().Where(p => p.Nome.StartsWith(txtNomeFiltro.Text));
            DataGridListaPessoas.IsReadOnly = true;

        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            // Fecha a tela
            this.Close();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            // pega o item Pessoa selecionado da Grid de Pessoas
            var selectedItem = DataGridListaPessoas.SelectedItem;
            // Se existir o item
            if (selectedItem != null)
            {
                var pessoa = (ViewModelPessoaGrid)selectedItem;
                _windowPedido.txtPessoaId.Text = pessoa.Id.ToString();
                _windowPedido.lblNomePessoa.Content = pessoa.Nome;  
                
            }
            // Fecha a tela
            this.Close();
        }

        private void btnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            CarregaListaPessoas();
        }
    }
}
