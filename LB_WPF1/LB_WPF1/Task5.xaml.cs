using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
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
    /// Логика взаимодействия для Task5.xaml
    /// </summary>
    public partial class Task5 : Window
    {
        public Task5()
        {
            InitializeComponent();
        }
        private void Button_Task5_Click1(object sender, RoutedEventArgs e)
        {
            if (IsOnlyDigits(textBox.Text)) 
            { 
                string input = textBox.Text + "*0.45359237";
                string value = new DataTable().Compute(input,null).ToString();
                textBlock.Text = value;
            }
            else
            {
                textBlock.Text = "Помилка, не число";
            }
            
        }
        bool IsOnlyDigits(string input)
        {
            return input.All(char.IsDigit);
        }
    }
}
