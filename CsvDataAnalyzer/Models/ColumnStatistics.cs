namespace CsvDataAnalyzer.Models
{
    public class ColumnStatistics
    {
        public string ColumnName { get; set; } = string.Empty;

        public int RowCount { get; set; }
        public int NumericCount { get; set; }
        public int EmptyCount { get; set; }
        public int DistinctCount { get; set; }

        public double? Min { get; set; }
        public double? Max { get; set; }
        public double? Average { get; set; }
    }
}
