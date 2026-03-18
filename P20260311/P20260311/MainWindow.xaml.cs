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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace P20260311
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

        private void belepes_Click(object sender, RoutedEventArgs e)
        {
            menuAblak menuAblak = new menuAblak();
            menuAblak.Show();
        }

        private void kilepes_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
