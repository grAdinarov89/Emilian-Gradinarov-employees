using Employees.Core.Entities;

namespace Employees.Core.Interfaces
{
    public interface IWorkPeriodCalculator
    {
        IEnumerable<EmployeePairResult> Calculate(IEnumerable<EmployeeProject> records);
    }
}
