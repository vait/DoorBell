using Avalonia.Controls;

namespace DoorBell.Presentation.Views;

public partial class DevelopingWindow : Window
{
    public DevelopingWindow()
    {
        InitializeComponent();
    }

    private void OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}