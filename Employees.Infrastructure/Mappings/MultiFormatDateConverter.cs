using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;
using System.Globalization;

namespace Employees.Infrastructure.Mappings
{
    public class MultiFormatDateConverter : DefaultTypeConverter
    {
        private readonly string[] _formats;
        private readonly bool _nullIsToday;

        public MultiFormatDateConverter(string[] formats, bool nullIsToday = false)
        {
            _formats = formats;
            _nullIsToday = nullIsToday;
        }

        public override object ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
        {
            if (string.IsNullOrWhiteSpace(text) || (_nullIsToday && text.Equals("NULL", StringComparison.OrdinalIgnoreCase)))
                return DateTime.Today;

            if (DateTime.TryParseExact(text, _formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                return dt;

            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;

            throw new TypeConverterException(this, memberMapData, text, row.Context, $"Invalid date: {text}");
        }
    }
}
