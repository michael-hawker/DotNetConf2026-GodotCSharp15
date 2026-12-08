using CommunityToolkit.Mvvm.Messaging.Messages;
using Godot;

namespace GodotNet11.Helpers;

public record ExplosionMessage(Node2D obj1, Node2D obj2);

public class TogglePauseRequestMessage : RequestMessage<bool>; 