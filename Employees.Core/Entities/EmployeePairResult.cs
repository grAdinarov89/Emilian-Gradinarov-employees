using System.ComponentModel;

namespace Employees.Core.Entities
{
    public class EmployeePairResult
    {
        [DisplayName("Employee ID #1")]
        public int Employee1 { get; set; }
        [DisplayName("Employee ID #2")]
        public int Employee2 { get; set; }
        [DisplayName("Project ID")]
        public int ProjectId { get; set; }
        [DisplayName("Days Worked")]
        public int DaysWorked { get; set; }
    }
}
