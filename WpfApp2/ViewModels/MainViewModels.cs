using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp2.Models;
namespace WpfApp2.ViewModels
{
    public partial class MainViewModels:ObservableObject
    {
        private MatixGenerator generator=new MatixGenerator();
        private FileService fileService=new FileService();
        [ObservableProperty]
        private int size = 3;


        [ObservableProperty]
        private string rangeMinText = "";
        [ObservableProperty]
        private string rangeMaxText = "";

        [ObservableProperty]
        private double b = 0;

        //Массивы:
        [ObservableProperty]
        private double[,] matrixA;

        [ObservableProperty]
        private double[] matrixCells=Array.Empty<double>();

        [ObservableProperty]
        private int[] matrixC;
        [ObservableProperty]
        private string matrixCText;
        [ObservableProperty]
        private double[] matrixX;
        [ObservableProperty]
        private string matrixXText;

        [ObservableProperty]
        private double sumMainDiag;

        [ObservableProperty]
        private double[] sortedX;
        [ObservableProperty]
        private string sortedXText;

        [ObservableProperty]
        private int[] matrixCCells = Array.Empty<int>();
        [ObservableProperty]
        private double[] matrixXCells = Array.Empty<double>();
        [ObservableProperty]
        private double[] sortedMatrixXCells = Array.Empty<double>();


        [RelayCommand]
        private void Create()
        {
            if(string.IsNullOrEmpty(rangeMinText) || string.IsNullOrEmpty(rangeMaxText))
            {
                MessageBox.Show("Введите все значения диапозона!!!");
                return;
            }
            double min = double.Parse(RangeMinText.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
            double max = double.Parse(RangeMaxText.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);

            if (B <= 0)
            {
                MessageBox.Show("Переменная b должна быть больше 0!!!");
                return;
            }
            if (Size <= 0)
            {
                MessageBox.Show("Размер матрицы должен быть больше 0!!!");
                return;
            }
            if (min > max)
            {
                MessageBox.Show("Минимум не должен быть больше максимума!!!");
                return;
            }

            MatrixA = generator.MatrixCreator(Size, min, max);
            MatrixCells=MatrixA.Cast<double>().ToArray();

            MatrixC = generator.FibonacciCreator(Size);
            MatrixCCells = MatrixC;


            SumMainDiag = generator.CalculateSum(MatrixA, Size);

            MatrixX = generator.CalculateX(MatrixA, MatrixC, Size, B, SumMainDiag);
            MatrixXCells = MatrixX;

            SortedX = generator.SortOfShell(MatrixX);
            SortedMatrixXCells = SortedX;

            fileService.SaveReport(Size,min,max,B,MatrixA,MatrixC,SumMainDiag,MatrixX,SortedX);

          
        }
    }
}
