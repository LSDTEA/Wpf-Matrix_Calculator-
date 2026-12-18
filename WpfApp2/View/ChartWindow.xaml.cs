using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfApp2.ViewModels;
namespace WpfApp2.View
{
    /// <summary>
    /// Логика взаимодействия для ChartWindow.xaml
    /// </summary>
    public partial class ChartWindow : Window
    {
        private double[] x;
        private double[] sortedX;
        public ChartWindow(double[] x, double[] sortedX)
        {
            InitializeComponent();
            DataContext = new ChartViewModel(x, sortedX);
            this.x = x;
            this.sortedX = sortedX;
        }

        private void BackToReport_Click(object sender, RoutedEventArgs e)
        {
            ReportWindow window = new ReportWindow(x, sortedX);
            window.Show();
            this.Close();
        }
    }
}
