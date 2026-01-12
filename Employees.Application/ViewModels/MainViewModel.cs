using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Employees.Core.Entities;
using Employees.Core.Interfaces;
using System.Collections.ObjectModel;

namespace Employees.Application.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ICsvLoader _csvLoader;
        private readonly IWorkPeriodCalculator _calculator;

        public ObservableCollection<EmployeePairResult> Results { get; } = new();

        public MainViewModel(ICsvLoader csvLoader, IWorkPeriodCalculator calculator)
        {
            _csvLoader = csvLoader;
            _calculator = calculator;

            LoadDataCommand = new AsyncRelayCommand<string>(LoadDataAsync);
        }

        public IAsyncRelayCommand<string> LoadDataCommand { get; }

        private async Task LoadDataAsync(string filePath)
        {
            var data = await _csvLoader.LoadAsync(filePath);

            var results = await Task.Run(() =>
                _calculator.Calculate(data)
                           .OrderByDescending(r => r.DaysWorked)
                           .ToList());

            Results.Clear();
            foreach (var r in results)
                Results.Add(r);
        }
    }
}
