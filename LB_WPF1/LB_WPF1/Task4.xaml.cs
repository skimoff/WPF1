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
using static System.Net.Mime.MediaTypeNames;

namespace LB_WPF1
{
    /// <summary>
    /// Логика взаимодействия для Task4.xaml
    /// </summary>
    public partial class Task4 : Window
    {
        public Task4()
        {
            InitializeComponent();
        }
        private void Button_Task4_Click1(object sender, RoutedEventArgs e)
        {
            B1.Visibility = Visibility.Collapsed;
        }
        private void Button_Task4_Click2(object sender, RoutedEventArgs e)
        {
            B2.Visibility = Visibility.Collapsed;
            B4.Visibility = Visibility.Collapsed;
        }
        private void Button_Task4_Click3(object sender, RoutedEventArgs e)
        {
            B3.Visibility = Visibility.Collapsed;
            B1.Visibility = Visibility.Visible;
        }
        private void Button_Task4_Click4(object sender, RoutedEventArgs e)
        {
            B2.Visibility=Visibility.Visible;
            B4.Visibility=Visibility.Collapsed;
        }
        private void Button_Task4_Click5(object sender, RoutedEventArgs e)
        {
            B5.Visibility = Visibility.Collapsed;
            B4.Visibility = Visibility.Visible;
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            B1.Visibility=Visibility.Visible;
            B2.Visibility=Visibility.Visible;
            B3.Visibility=Visibility.Visible;
            B4.Visibility=Visibility.Visible;
            B5.Visibility=Visibility.Visible;
        }
    }
}
