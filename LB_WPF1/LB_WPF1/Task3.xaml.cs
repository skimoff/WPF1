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

namespace LB_WPF1
{
    /// <summary>
    /// Логика взаимодействия для Task3.xaml
    /// </summary>
    public partial class Task3 : Window
    {
        public Task3()
        {
            InitializeComponent();
        }
        private void Button_Task3_Click1(object sender, RoutedEventArgs e)
        {
            text.Visibility = Visibility.Collapsed;
        }
        private void Button_Task3_Click2(object sender, RoutedEventArgs e)
        {
            text.Visibility = Visibility.Visible;
        }
        private void Button_Task3_Click3(object sender, RoutedEventArgs e)
        {
            text.Text = "";
        }
    }
}
