using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Employees.Core.Entities;
using Employees.Core.Interfaces;
using Employees.Presentation.Interfaces;
using System.Collections.ObjectModel;

namespace Employees.Presentation.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ICsvLoader _csvLoader;
        private readonly IEmployeePairAnalyzer _pairAnalyzer;
        private readonly IFileDialogService _fileDialogService;
        private readonly IMessageService _messageService;

        [ObservableProperty]
        private bool _hasResults;

        public MainViewModel(
            ICsvLoader csvLoader,
            IEmployeePairAnalyzer pairAnalyzer,
            IFileDialogService fileDialogService,
            IMessageService messageService)
        {
            _csvLoader = csvLoader ?? throw new ArgumentNullException(nameof(csvLoader));
            _pairAnalyzer = pairAnalyzer ?? throw new ArgumentNullException(nameof(pairAnalyzer));
            _fileDialogService = fileDialogService ?? throw new ArgumentNullException(nameof(fileDialogService));
            _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));

            LoadCsvCommand = new AsyncRelayCommand(ExecuteLoadCsvAsync);
        }

        public ObservableCollection<EmployeePairResult> Results { get; } = new();

        public IAsyncRelayCommand LoadCsvCommand { get; }        

        private async Task ExecuteLoadCsvAsync()
        {
            try
            {
                var filePath = await _fileDialogService.PickFileAsync("CSV Files (*.csv)|*.csv");

                if (string.IsNullOrEmpty(filePath))
                {
                    HasResults = false;
                    return;
                }

                var data = await _csvLoader.LoadAsync(filePath);

                if (data == null || !data.Any())
                {
                    HasResults = false;
                    await _messageService.ShowMessageAsync("No data found in CSV file.", "Info", MessageType.Info);
                    return;
                }

                var longestPair = await Task.Run(() =>
                    _pairAnalyzer.GetLongestWorkingPair(data));

                Results.Clear();

                if (longestPair == null || longestPair.ProjectDetails == null || longestPair.ProjectDetails.Count == 0)
                {
                    HasResults = false;
                    return;
                }

                foreach (var project in longestPair.ProjectDetails)
                {
                    Results.Add(project);
                }

                HasResults = true;
            }
            catch (Exception ex)
            {
                await _messageService.ShowMessageAsync(ex.Message, "CSV Error", MessageType.Warning);
            }
        }
    }
}
