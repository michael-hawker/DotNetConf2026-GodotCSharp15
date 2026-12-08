using CommunityToolkit.Mvvm.Messaging;
using Godot;

namespace GodotNet11.Helpers;

public partial class CustomLogger : Logger
{
    public override void _LogMessage(string message, bool error)
    {
        base._LogMessage(message, error);
        
        StrongReferenceMessenger.Default.Send<LogMessage>(new(message, error));
    }
}

public record LogMessage(string Message, bool Error);
