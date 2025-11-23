using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace CsvDataAnalyzer.Services
{
    public class CsvLoader
    {
        public DataTable LoadCsv(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Dateipfad darf nicht leer sein.", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Datei nicht gefunden.", filePath);

            var lines = File.ReadAllLines(filePath, new UTF8Encoding(false));
            if (lines.Length == 0)
                throw new InvalidOperationException("Die CSV-Datei ist leer.");

            char separator = DetectSeparator(lines[0]);

            var table = new DataTable("CsvData");

            // Header
            string[] headers = SplitCsvLine(lines[0], separator);
            foreach (var header in headers)
            {
                string colName = string.IsNullOrWhiteSpace(header)
                    ? "Spalte_" + (table.Columns.Count + 1)
                    : header.Trim();
                if (table.Columns.Contains(colName))
                {
                    int index = 2;
                    string baseName = colName;
                    while (table.Columns.Contains(colName))
                    {
                        colName = baseName + "_" + index;
                        index++;
                    }
                }
                table.Columns.Add(colName, typeof(string));
            }

            // Daten
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                string[] values = SplitCsvLine(lines[i], separator);
                var row = table.NewRow();

                for (int c = 0; c < table.Columns.Count; c++)
                {
                    string value = c < values.Length ? values[c] : string.Empty;
                    row[c] = value;
                }

                table.Rows.Add(row);
            }

            return table;
        }

        private static char DetectSeparator(string headerLine)
        {
            int commaCount = headerLine.Count(c => c == ',');
            int semicolonCount = headerLine.Count(c => c == ';');

            return semicolonCount >= commaCount ? ';' : ',';
        }

        private static string[] SplitCsvLine(string line, char separator)
        {
            // einfache Variante ohne Quote-Handling
            return line.Split(separator);
        }
    }
}
