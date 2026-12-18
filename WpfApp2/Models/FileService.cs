using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace WpfApp2.Models
{
    public class FileService
    {
        public void SaveReport(int size, double rangeMin, double rangeMax, double b, double[,] matrixA, int[] matrixC, double s, double[] x,double[] sortedX)
        {
            string text = "ИСХОДНЫЕ ДАННЫЕ\n";
            text += $"Размер матрицы: {size}\n";
            text += $"Диапазон: от {rangeMin} до {rangeMax}\n";
            text += $"B = {b}\n\n";
            text += "Матрица A:\n";

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    text += matrixA[i, j] + "\t";
                }
                text += "\n";
            }

            text += "\nМассив C:\n";
            text += string.Join("  ", matrixC);

            text += $"\n\nСумма главной диагонали S = {s}\n";
            text += "\nИсходный массив X:\n";
            text += string.Join("  ", x);

            text += "\n\nОтсортированный массив X:\n";
            text += string.Join("  ", sortedX);

            File.WriteAllText("Report.txt", text);
        }

        public string ReadReport()
        {
            return File.ReadAllText("Report.txt");
        }

        public void  UpdateReport(string text)
        {
            File.WriteAllText("Report.txt", text);
        }
    }
}
