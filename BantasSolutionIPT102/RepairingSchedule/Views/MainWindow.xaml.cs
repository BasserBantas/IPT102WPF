using Framework.Data;
using Framework.Repositories;
using Framework.Services;
using Microsoft.Extensions.Configuration;
using RepairingSchedule.ViewModels;
using System.Windows;

namespace RepairingSchedule.Views
{
    public partial class MainWindow : Window
    {
        // Constructor-injected MainViewModel from DI
        public MainWindow(MainViewModel mainVM)
        {
            InitializeComponent();

            // Set DataContext after InitializeComponent
            DataContext = mainVM;
        }
    }
}