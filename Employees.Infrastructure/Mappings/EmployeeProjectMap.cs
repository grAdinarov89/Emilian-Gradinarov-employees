using CsvHelper.Configuration;
using Employees.Core.Entities;

namespace Employees.Infrastructure.Mappings
{
    public sealed class EmployeeProjectMap : ClassMap<EmployeeProject>
    {
        public EmployeeProjectMap(string[] supportedFormats)
        {
            Map(m => m.EmpId).Name("EmpID");
            Map(m => m.ProjectId).Name("ProjectID");

            Map(m => m.DateFrom)
                .Name("DateFrom")
                .TypeConverter(new MultiFormatDateConverter(supportedFormats, true)); // NULL → today

            Map(m => m.DateTo)
                .Name("DateTo")
                .TypeConverter(new MultiFormatDateConverter(supportedFormats, true)); // NULL → today
        }
    }
}
