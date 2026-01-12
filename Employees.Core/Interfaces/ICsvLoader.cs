using Employees.Core.Entities;

namespace Employees.Core.Interfaces
{
    public interface ICsvLoader
    {
        Task<IList<EmployeeProject>> LoadAsync(string filePath);
    }
}
