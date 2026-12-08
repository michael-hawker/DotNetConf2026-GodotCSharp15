using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using twodog;

namespace GodotNet11;

public partial class Overlay : UserControl
{    
    private GodotSession? _session;
    
    public Overlay()
    {
        InitializeComponent();
    }

    private void OnPauseButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        _session.IsPaused = !_session.IsPaused;
        PauseButton.Content = _session.IsPaused ? "Resume" : "Pause";
    }
}