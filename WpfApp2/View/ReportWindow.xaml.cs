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
    /// Логика взаимодействия для ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        private double[] x;
        private double[] sortedX;
        public ReportWindow(double[] x, double[] sortedX)
        {
            InitializeComponent();
            DataContext=new ReportViewModel();
            this.x=x;
            this.sortedX=sortedX;
        }

        private void OpenChart_Click(object sender, RoutedEventArgs e)
        {
            ChartWindow window=new ChartWindow(x, sortedX);
            window.Show();
            this.Close();
        }
        private void BackToMas_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }

    }
}
