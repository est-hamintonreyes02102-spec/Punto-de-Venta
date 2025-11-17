using LiveCharts;
using LiveCharts.Wpf;
using POS.Application.Interfaces.Services;
using POS.Presentation.Commands;
using System;
using System.Linq;
using System.Windows.Input;

namespace POS.Presentation.ViewModels
{
    public class ReportViewModel : ViewModelBase
    {
        private readonly IReportService _reportService;

        private DateTime _startDate = DateTime.Now.AddDays(-30);
        private DateTime _endDate = DateTime.Now;
        private SeriesCollection _salesChartData;
        private string[] _labels;

        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public SeriesCollection SalesChartData
        {
            get => _salesChartData;
            set { _salesChartData = value; OnPropertyChanged(); }
        }

        public string[] Labels
        {
            get => _labels;
            set { _labels = value; OnPropertyChanged(); }
        }

        public ICommand GenerateReportCommand { get; }

        public ReportViewModel(IReportService reportService)
        {
            _reportService = reportService;
            GenerateReportCommand = new RelayCommand(GenerateReport);
            GenerateReport(null);
        }

        private async void GenerateReport(object parameter)
        {
            var salesData = await _reportService.GetSalesByDateAsync(StartDate, EndDate);

            var values = new ChartValues<decimal>(salesData.Values);
            var labels = salesData.Keys.Select(d => d.ToString("d MMM")).ToArray();

            SalesChartData = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Ventas",
                    Values = values
                }
            };
            Labels = labels;
        }
    }
}
