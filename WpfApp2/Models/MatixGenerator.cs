using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp2.Models
{
    public class MatixGenerator
    {
        public double[,] MatrixCreator(int m, double rangeA, double rangeB)
        {
            double[,] masA = new double[m, m];
            Random rand = new Random();
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    masA[i, j] =rangeA+ rand.NextDouble()*(rangeB-rangeA);
                }
            }
            return masA;

        }

        public int[] FibonacciCreator(int m)
        {
            int[] masC= new int[m];
            if (m > 0)
            {
                masC[0] = 1;
            }
            if (m > 1)
            {
                masC[1] = 1;
            }
            for(int i = 2; i < m; ++i)
            {
                masC[i] = masC[i - 1] + masC[i - 2];
            }
            return masC;
        }

        public double[] CalculateX(double[,] matrixA, int[] matrixC, int m, double b, double s)
        {
            double[] masX = new double[m];

            for (int i = 0; i < m; i++)
            {
                double p = (i == 0) ? 1 : masX[i - 1];

                double sum = 0;

                for (int k = 0; k < m; k++)
                {
                    sum += b / (0.5 * matrixA[k, i] + Math.Pow(matrixC[i], 2));
                }

                masX[i] = (s * matrixC[i] / p) * sum;
            }

            return masX;
        }

        public double CalculateSum(double[,] matrixA, int m)
        {
            double sum = 0;

            for (int i = 0; i < m; i++)
            {
                sum += matrixA[i, i];
            }

            return sum;
        }

        public double[] SortOfShell(double[] mas)
        {
            double[] copyMas=(double[]) mas.Clone();
            for(int i = copyMas.Length / 2; i > 0; i /= 2)
            {
                for(int j = i;j<copyMas.Length;j++)
                {
                    double temp =copyMas[j];
                    int empty = j;
                    while (empty >= i && copyMas[empty - i] > temp)
                    {
                        copyMas[empty] = copyMas[empty - i];
                        empty -= i;
                    }
                    copyMas[empty] = temp;
                }
                
            }
            return copyMas;
        }
    }
}
