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
using WpfApp.Models.Enums;

namespace WpfApp.Views
{
    /// <summary>
    /// Interaction logic for CadPedido.xaml
    /// </summary>
    public partial class CadPedido : Window
    {
        public CadPedido()
        {            
            InitializeComponent();
            // Popula o ComboBox com os valores do enum
            cmbStatus.ItemsSource = Enum.GetValues(typeof(EStatusPedido));
            cmbFormaPagamento.ItemsSource = Enum.GetValues(typeof(EFormaPagamentoPedido));

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

        }

        private void btnNovoProduto_Click(object sender, RoutedEventArgs e)
        {
            CadPedidoProduto CadPedidoProdutoWindow = new CadPedidoProduto();
            CadPedidoProdutoWindow.Show();
        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
