using Employees.Presentation.Interfaces;
using Microsoft.Win32;

namespace Employees.Presentation.Services
{
    public class FileDialogService : IFileDialogService
    {
        public Task<string?> PickFileAsync(string filter)
        {
            var dialog = new OpenFileDialog { Filter = filter };
            var result = dialog.ShowDialog() == true ? dialog.FileName : null;
            return Task.FromResult(result);
        }
    }
}
