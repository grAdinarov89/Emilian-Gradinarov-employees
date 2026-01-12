using Employees.Core.Entities;
using Employees.Core.Interfaces;

namespace Employees.Infrastructure.Services
{
    public class EmployeePairAnalyzer : IEmployeePairAnalyzer
    {
        private readonly IWorkPeriodCalculator _calculator;

        public EmployeePairAnalyzer(IWorkPeriodCalculator calculator)
        {
            _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        }

        public PairAnalysisResult? GetLongestWorkingPair(IEnumerable<EmployeeProject>? data)
        {
            if (data == null) return null;

            var grouped = _calculator.Calculate(data)
                .GroupBy(r => new { r.Employee1, r.Employee2 })
                .Select(g => new PairAnalysisResult
                {
                    Employee1 = g.Key.Employee1,
                    Employee2 = g.Key.Employee2,
                    TotalDaysWorked = g.Sum(x => x.DaysWorked),
                    ProjectDetails = g.ToList()
                });

            return grouped
                .OrderByDescending(x => x.TotalDaysWorked)
                .FirstOrDefault(); // may be null if no data
        }
    }
}
