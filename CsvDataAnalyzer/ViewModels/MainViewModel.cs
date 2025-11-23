using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using CsvDataAnalyzer.Infrastructure;
using CsvDataAnalyzer.Models;
using CsvDataAnalyzer.Services;
using Microsoft.Win32;

namespace CsvDataAnalyzer.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly CsvLoader _csvLoader;
        private readonly CsvAnalyzer _csvAnalyzer;

        private DataView? _csvView;
        private string? _filePath;
        private string _statusText = "Bereit.";
        private string _summaryText = string.Empty;

        public MainViewModel()
        {
            _csvLoader = new CsvLoader();
            _csvAnalyzer = new CsvAnalyzer();

            ColumnStatistics = new ObservableCollection<ColumnStatistics>();

            OpenFileCommand = new RelayCommand(_ => OpenFile());
            ExportAnalysisCommand = new RelayCommand(_ => ExportAnalysis(), _ => HasStatistics);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public DataView? CsvView
        {
            get => _csvView;
            set { _csvView = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ColumnStatistics> ColumnStatistics { get; }

        public string? FilePath
        {
            get => _filePath;
            set { _filePath = value; OnPropertyChanged(); }
        }

        public string StatusText
        {
            get => _statusText;
            set { _statusText = value; OnPropertyChanged(); }
        }

        public string SummaryText
        {
            get => _summaryText;
            set { _summaryText = value; OnPropertyChanged(); }
        }

        public bool HasStatistics => ColumnStatistics.Count > 0;

        public ICommand OpenFileCommand { get; }
        public ICommand ExportAnalysisCommand { get; }

        private void OpenFile()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "CSV-Dateien (*.csv;*.txt)|*.csv;*.txt|Alle Dateien (*.*)|*.*",
                Title = "CSV-Datei auswählen"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    FilePath = dialog.FileName;
                    StatusText = "Lade Datei...";

                    var table = _csvLoader.LoadCsv(FilePath);
                    CsvView = table.DefaultView;

                    RefreshStatistics(table);

                    StatusText = $"Datei geladen: {Path.GetFileName(FilePath)} ({table.Rows.Count} Zeilen, {table.Columns.Count} Spalten)";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler beim Laden der Datei:\n{ex.Message}", "Fehler",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    StatusText = "Fehler beim Laden der Datei.";
                }
            }
        }

        private void RefreshStatistics(DataTable table)
        {
            ColumnStatistics.Clear();

            var stats = _csvAnalyzer.Analyze(table);
            foreach (var s in stats)
            {
                ColumnStatistics.Add(s);
            }

            SummaryText = $"Spalten: {table.Columns.Count}, Zeilen: {table.Rows.Count}. " +
                          $"Numeric-Spalten: {CountNumericColumns()}.";
            OnPropertyChanged(nameof(HasStatistics));
        }

        private int CountNumericColumns()
        {
            int count = 0;
            foreach (var stat in ColumnStatistics)
            {
                if (stat.NumericCount > 0)
                    count++;
            }
            return count;
        }

        private void ExportAnalysis()
        {
            if (ColumnStatistics.Count == 0)
                return;

            var dialog = new SaveFileDialog
            {
                Filter = "CSV-Dateien (*.csv)|*.csv|Alle Dateien (*.*)|*.*",
                Title = "Analyse exportieren",
                FileName = "CsvAnalysis.csv"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("ColumnName;RowCount;NumericCount;EmptyCount;DistinctCount;Min;Max;Average");

                    foreach (var stat in ColumnStatistics)
                    {
                        sb.AppendLine(string.Join(";", new[]
                        {
                            Escape(stat.ColumnName),
                            stat.RowCount.ToString(),
                            stat.NumericCount.ToString(),
                            stat.EmptyCount.ToString(),
                            stat.DistinctCount.ToString(),
                            stat.Min?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty,
                            stat.Max?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty,
                            stat.Average?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty
                        }));
                    }

                    File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(false));
                    StatusText = $"Analyse exportiert: {dialog.FileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler beim Export:\n{ex.Message}", "Fehler",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private static string Escape(string value)
        {
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
