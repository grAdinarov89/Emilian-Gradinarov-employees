using CsvHelper;
using CsvHelper.Configuration;
using Employees.Core.Entities;
using Employees.Core.Interfaces;
using Employees.Infrastructure.Mappings;
using System.Globalization;

namespace Employees.Infrastructure.Services
{
    public class CsvLoader : ICsvLoader
    {
        private readonly string[] _supportedFormats;
        private readonly string[] _expectedHeader = { "EmpID", "ProjectID", "DateFrom", "DateTo" };

        public CsvLoader(string[]? supportedFormats = null)
        {
            _supportedFormats = supportedFormats ?? new[]
            {
                "yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy", "dd/MM/yyyy", "d/M/yyyy", "yyyy/MM/dd"
            };
        }

        public async Task<IList<EmployeeProject>> LoadAsync(string filePath)
        {
            using var reader = new StreamReader(filePath);

            // Peek first line
            string? firstLine = await reader.ReadLineAsync();
            bool hasHeader = false;

            if (!string.IsNullOrWhiteSpace(firstLine))
            {
                var parts = firstLine.Split(',').Select(s => s.Trim()).ToArray();

                hasHeader = parts.Length >= _expectedHeader.Length &&
                            _expectedHeader
                                .Select((h, i) => string.Equals(h, parts[i], StringComparison.OrdinalIgnoreCase))
                                .All(x => x);

                if (!hasHeader) throw new InvalidDataException($"CSV header invalid!\nExpected: {string.Join(", ", _expectedHeader)}");                
            }

            // Reset reader
            reader.BaseStream.Seek(0, SeekOrigin.Begin);
            reader.DiscardBufferedData();

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = hasHeader,
                TrimOptions = TrimOptions.Trim,
                IgnoreBlankLines = true
            };

            using var csv = new CsvReader(reader, config);
            csv.Context.RegisterClassMap(new EmployeeProjectMap(_supportedFormats));

            var records = new List<EmployeeProject>();

            await foreach (var record in csv.GetRecordsAsync<EmployeeProject>())
            {
                records.Add(record);
            }

            return records;
        }
    }
}
