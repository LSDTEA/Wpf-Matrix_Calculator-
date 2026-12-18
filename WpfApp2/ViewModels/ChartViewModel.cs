using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
namespace WpfApp2.ViewModels
{
    public partial class ChartViewModel:ObservableObject
    {
        [ObservableProperty]
        private ISeries[] series;

        public ChartViewModel(double[] x, double[] sortedX)
        {
            Series = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name="Исходный массив X",
                    Values=x
                },
                new LineSeries<double>
                {
                    Name="Отсортированный массив X",
                    Values=sortedX
                }
            };

        }

    }
    
}
