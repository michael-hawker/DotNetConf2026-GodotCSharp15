using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using twodog;

namespace GodotNet11;

// Composites the game's viewport inside this window through 2dog.avalonia's GodotControl.
// Unlike native window embedding, Avalonia controls can render on top of the running game.
// (In the 2dog repository, demos/showcase/showcase.avalonia is the XAML variant of this
// window; the two are kept in sync by hand.)
public partial class MainWindow : Window
{
    private readonly string[] _extraArgs;
    private GodotSession? _session;

    public MainWindow(string[] extraArgs)
    {
        _extraArgs = extraArgs;
        InitializeComponent(); 
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        if (_session is not null) return;

        // Command-line arguments are forwarded to Godot (--quit-after, --verbose, ...).
        _session = new GodotSession(new GodotSessionOptions
        {
            Project = "GodotNet11",
            ExtraArgs = _extraArgs,
        });
        _session.QuitRequested += (_, _) => Close();
        GodotView.Session = _session;
        _session.Start();

        // Get our main Godot Script
        if (_session.Engine.Tree.CurrentScene is Main main)
        {
            Hud.Attach(main.Messenger);
        }
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        base.OnClosing(e);
        if (e.Cancel) return;

        // Tear down before the window dies: the engine must be gone before the process
        // exits (2dog unloads libgodot during process exit on Windows).
        _session?.Dispose();
        _session = null;
    }
}
