using System.Windows;
using CsvDataAnalyzer.ViewModels;

namespace CsvDataAnalyzer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
