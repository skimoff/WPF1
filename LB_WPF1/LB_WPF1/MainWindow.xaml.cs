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

namespace LB_WPF1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static Task1 task1;
        public static Task2 task2;
        public static Task3 task3;
        public static Task4 task4;
        public static Task5 task5;
        public static Task6 task6;
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private void Button_Task1_Click(object sender, RoutedEventArgs e)
        {
            if(task1 == null)
            {
                task1 = new Task1();
                task1.Show();
            }
        }
        private void Button_Task2_Click(object sender, RoutedEventArgs e)
        {
            if (task2 == null)
            {
                task2 = new Task2();
                task2.Show();
            }
        }
        private void Button_Task3_Click(object sender, RoutedEventArgs e)
        {
            if (task3 == null)
            {
                task3 = new Task3();
                task3.Show();
            }
        }
        private void Button_Task4_Click(object sender, RoutedEventArgs e)
        {
            if (task4 == null)
            {
                task4 = new Task4();
                task4.Show();
            }
        }
        private void Button_Task5_Click(object sender, RoutedEventArgs e)
        {
            if (task5 == null)
            {
                task5 = new Task5();
                task5.Show();
            }
        }
        private void Button_Task6_Click(object sender, RoutedEventArgs e)
        {
            if (task6 == null)
            {
                task6 = new Task6();
                task6.Show();
            }
        }

    }
}
