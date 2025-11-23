using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using CsvDataAnalyzer.Models;

namespace CsvDataAnalyzer.Services
{
    public class CsvAnalyzer
    {
        public List<ColumnStatistics> Analyze(DataTable table)
        {
            var result = new List<ColumnStatistics>();

            if (table == null)
                throw new ArgumentNullException(nameof(table));

            foreach (DataColumn column in table.Columns)
            {
                var stats = new ColumnStatistics
                {
                    ColumnName = column.ColumnName,
                    RowCount = table.Rows.Count
                };

                var distinctValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                double sum = 0;
                double min = double.MaxValue;
                double max = double.MinValue;

                foreach (DataRow row in table.Rows)
                {
                    var raw = row[column]?.ToString() ?? string.Empty;
                    string value = raw.Trim();

                    if (string.IsNullOrEmpty(value))
                    {
                        stats.EmptyCount++;
                        continue;
                    }

                    distinctValues.Add(value);

                    if (double.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                    {
                        stats.NumericCount++;
                        sum += number;
                        if (number < min) min = number;
                        if (number > max) max = number;
                    }
                }

                stats.DistinctCount = distinctValues.Count;

                if (stats.NumericCount > 0)
                {
                    stats.Min = min;
                    stats.Max = max;
                    stats.Average = sum / stats.NumericCount;
                }

                result.Add(stats);
            }

            return result;
        }
    }
}
