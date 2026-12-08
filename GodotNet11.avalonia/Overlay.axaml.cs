using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using CommunityToolkit.Mvvm.Messaging;
using GodotNet11.Helpers;
using twodog;

namespace GodotNet11;

public partial class Overlay : UserControl
{    
    private IMessenger? _messenger;
    
    public Overlay()
    {
        InitializeComponent();
    }
    
    public void Attach(IMessenger messenger)
    {
        _messenger = messenger;
        _messenger.Register<LogMessage>(this, OnLogMessageReceived);
    }

    private void OnLogMessageReceived(object sender, LogMessage message)
    {
        LogText.Text += $"{message.Message}";
    }

    private void OnPauseButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (_messenger is null) return;
        
        var response = _messenger.Send<TogglePauseRequestMessage>();
        PauseButton.Content = response.Response ? "Resume" : "Pause";
    }
}