using Employees.Core.Entities;
using Employees.Core.Interfaces;

namespace Employees.Infrastructure.Services
{
    public sealed class WorkPeriodCalculator : IWorkPeriodCalculator
    {
        public IEnumerable<EmployeePairResult> Calculate(IEnumerable<EmployeeProject> records)
        {
            if (records == null) yield break;

            var groupedByProject = records.GroupBy(r => r.ProjectId);

            foreach (var projectGroup in groupedByProject)
            {
                var employees = projectGroup.ToList();

                for (int i = 0; i < employees.Count; i++)
                {
                    for (int j = i + 1; j < employees.Count; j++)
                    {
                        var emp1 = employees[i];
                        var emp2 = employees[j];

                        var overlap = GetOverlapDays(emp1.DateFrom, emp1.DateTo, emp2.DateFrom, emp2.DateTo);

                        if (overlap > 0)
                        {
                            yield return new EmployeePairResult
                            {
                                Employee1 = emp1.EmpId,
                                Employee2 = emp2.EmpId,
                                ProjectId = projectGroup.Key,
                                DaysWorked = overlap
                            };
                        }
                    }
                }
            }
        }

        private static int GetOverlapDays(DateTime start1, DateTime? end1, DateTime start2, DateTime? end2)
        {
            var actualEnd1 = end1 ?? DateTime.Today;
            var actualEnd2 = end2 ?? DateTime.Today;

            var overlapStart = start1 > start2 ? start1 : start2;
            var overlapEnd = actualEnd1 < actualEnd2 ? actualEnd1 : actualEnd2;

            return (overlapEnd - overlapStart).Days > 0 ? (overlapEnd - overlapStart).Days : 0;
        }
    }
}
