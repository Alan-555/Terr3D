using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.Modules;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Server.Entities;

/// <summary>
/// The canvas entity provides logic to render text to the screen
/// </summary>
public class Canvas : Entity
{
    public FontRenderer FontRenderer { get; private set; }



    string Console { get => FontRenderer.Console; set => FontRenderer.Console = value; }
    bool ConsoleActive
    {
        get => _consoleActive; set
        {
            _consoleActive = !_consoleActive;
            FontRenderer.DoShowConsole = _consoleActive;
        }
    }
    bool _consoleActive = false;

    List<string> _history = [];
    int _historyScrollIndex = -1;

    bool consoleShowsOutput = false;

    DebugConsole debugConsole;


    public Canvas(Scene scene, string name) : base(scene, name)
    {
        FontRenderer = AddComponent<FontRenderer>();
        EngineWindow.Instance.TextInput += KeyPressed;
        EngineWindow.Instance.KeyDown += KeyEvent;
        debugConsole = new(scene);
    }

    public void RenderLabel(string text, int order)
    {
        FontRenderer.RenderLabel(text, order);
    }


    public void KeyPressed(TextInputEventArgs e)
    {
        if (!ConsoleActive) return;
        if (consoleShowsOutput)
        {
            FontRenderer.Colour = Vector3.One;
            Console = "";
            consoleShowsOutput = false;
        }
        Console += e.AsString;
    }

    public void KeyEvent(KeyboardKeyEventArgs e)
    {
        if (EngineWindow.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.F2))
            ConsoleActive = !ConsoleActive;
        if (EngineWindow.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.F3))
            FontRenderer.DrawDebug = !FontRenderer.DrawDebug;
        if (!ConsoleActive) return;
        if (consoleShowsOutput)
        {
            FontRenderer.Colour = Vector3.One;
            Console = "";
            consoleShowsOutput = false;
        }
        if (EngineWindow.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Backspace))
        {
            if (Console.Length == 0) return;
            Console = Console[..^1];
            return;
        }
        bool up = EngineWindow.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Up);
        bool down = EngineWindow.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Down);
        if (up || down)
        {
            if(_history.Count==0) return;
            _historyScrollIndex += up ? 1 : -1;
            _historyScrollIndex = Math.Clamp(_historyScrollIndex, 0, _history.Count - 1);
            Console = _history[_historyScrollIndex];
        }
        if (EngineWindow.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Enter))
        {
            try
            {
                RunCommand(Console);
            }
            catch (Exception ee)
            {
                Diagnostics.Error(ee.ToString());
            }
        }
    }

    public void OutputToConsole(string str)
    {
        _historyScrollIndex = 0;
        if (str.StartsWith('\\'))
        {
            if (str.StartsWith("\\e"))
            {
                FontRenderer.Colour = (1,0,0);
                str = str.Replace("\\e","");
            }
        }
        Console = str;
        consoleShowsOutput = true;
    }

    public void RunCommand(string str)
    {
        _history.Insert(0,str);
        _historyScrollIndex = -1;
        var parts = str.Split(' ');
        var command = parts[0];
        string[] args = [];
        if (parts.Length > 1)
            args = parts[1..];
        for(int i = 0; i < args.Length; i++)
        {
            args[i] = args[i].Replace("\\_", " ");
        }
        Diagnostics.Debug($"Run cmd: {command}");
        var output = debugConsole.RunCommand(command, args);
        if (output != null)
        {
            OutputToConsole(output);
        }
        else
        {
            Console = "";
            ConsoleActive = false;
        }
    }

}