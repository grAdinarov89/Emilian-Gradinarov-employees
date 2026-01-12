using Employees.Core.Entities;

namespace Employees.Core.Interfaces
{
    public interface IEmployeePairAnalyzer
    {
        PairAnalysisResult? GetLongestWorkingPair(IEnumerable<EmployeeProject> data);
    }
}
