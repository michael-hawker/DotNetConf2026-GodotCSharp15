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
    public Overlay()
    {
        InitializeComponent();
        // TODO: Unregister
        StrongReferenceMessenger.Default.Register<LogMessage>(this, OnLogMessageReceived);
    }
    
    public void AttachGame(Main gameMain)
    {
        DataContext = gameMain;
    }

    private void OnLogMessageReceived(object sender, LogMessage message)
    {
        LogText.Text += $"{message.Message}";
    }

    private void OnPauseButton_OnClick(object? sender, RoutedEventArgs e)
    {
        var response = StrongReferenceMessenger.Default.Send<TogglePauseRequestMessage>();
        PauseButton.Content = response.Response ? "Resume" : "Pause";
    }
}