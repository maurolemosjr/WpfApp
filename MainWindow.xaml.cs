using System.Windows;
using WpfApp.Views;

namespace TesteBenner
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CadPessoa CadPessoaWindow = new CadPessoa();
            CadPessoaWindow.Show();
        }

        private void Button_Click_Sair(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}