using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp2.Models;

namespace WpfApp2.ViewModels
{
    public partial class ReportViewModel : ObservableObject
    {
        private FileService fileService = new FileService();

        [ObservableProperty]
        private string textOfReport;

        public ReportViewModel()
        {
            TextOfReport = fileService.ReadReport();
        }

        [RelayCommand]
        public void SaveReport()
        {
            fileService.UpdateReport(textOfReport);
        }
    }
}
