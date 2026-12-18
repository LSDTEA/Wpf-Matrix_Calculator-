using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp2.View;
using WpfApp2.ViewModels;

namespace WpfApp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModels();
        }

        private void OpenReportWindow(object sender, RoutedEventArgs e)
        {
            MainViewModels empty = (MainViewModels)DataContext;
            if(empty.MatrixX == null || empty.SortedX == null)
            {
                MessageBox.Show("Заполните все данные!!!");
                return;
            } 
            ReportWindow window = new ReportWindow(empty.MatrixX, empty.SortedX);
            window.Show();
            this.Close();
        }

        private void MainInputBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Разрешаем ввод только цифр
            e.Handled = !Regex.IsMatch(e.Text, @"^\d$");
        }
        private void InputBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string newText = textBox.Text.Remove( textBox.SelectionStart, textBox.SelectionLength);
            newText = newText.Insert(textBox.SelectionStart, e.Text);

            e.Handled = !Regex.IsMatch(newText, @"^-?\d*$");
        }
        private void InputBox_PreviewTextInput2(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string newText = textBox.Text.Remove(textBox.SelectionStart,textBox.SelectionLength);
            newText = newText.Insert(textBox.SelectionStart, e.Text);

            e.Handled = !Regex.IsMatch(newText, @"^-?\d*([,.]\d*)?$");
        }


    }
}