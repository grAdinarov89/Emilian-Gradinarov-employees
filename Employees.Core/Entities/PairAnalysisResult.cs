namespace Employees.Core.Entities
{
    public class PairAnalysisResult
    {
        public int Employee1 { get; set; }
        public int Employee2 { get; set; }
        public int TotalDaysWorked { get; set; }

        public List<EmployeePairResult> ProjectDetails { get; set; } = new();
    }
}
