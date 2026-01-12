namespace Employees.Presentation.Interfaces
{
    public interface IFileDialogService
    {
        Task<string?> PickFileAsync(string filter);
    }

}
