using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using DoorBell.Presentation.ViewModels;

namespace DoorBell.Presentation.Views
{
    public partial class MainView : UserControl
    {
        public MainView()
        {
            InitializeComponent();
        }

        private void OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (Application.Current?.ApplicationLifetime
                is IControlledApplicationLifetime lifetime)
            {
                lifetime.Shutdown();
            }
        }

        private void UserControl_Loaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            (this.DataContext as MainViewModel)!.OnLoaded(e);
        }
    }
}