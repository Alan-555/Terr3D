using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Server.Entities;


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
    public Canvas(Scene scene, string name) : base(scene, name)
    {
        FontRenderer = AddComponent<FontRenderer>();
        Screen.Instance.TextInput += KeyPressed;
        Screen.Instance.KeyDown += KeyEvent;
    }

    public void RenderLabel(string text, int order)
    {
        FontRenderer.RenderLabel(text, order);
    }


    public void KeyPressed(TextInputEventArgs e)
    {
        if (!ConsoleActive) return;
        Console += e.AsString;
    }

    public void KeyEvent(KeyboardKeyEventArgs e)
    {
        if (Screen.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.F2))
            ConsoleActive = !ConsoleActive;
        if (!ConsoleActive) return;
        if (Screen.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Backspace))
        {
            if (Console.Length == 0) return;
            Console = Console[..^1];
            return;
        }
        if (Screen.Instance.IsKeyDown(OpenTK.Windowing.GraphicsLibraryFramework.Keys.Enter))
        {
            try
            {
                RunCommand(Console);
            }
            catch(Exception ee)
            {
                Diagnostics.Error(ee.ToString());
            }
            Console = "";
            ConsoleActive = false;
        }
    }

    public void RunCommand(string str)
    {
        var parts = str.Split(' ');
        var command = parts[0];
        string[] args = [];
        if (parts.Length > 1)
            args = parts[1..];
        Diagnostics.Debug($"Run cmd: {command}");
        if (command == "tp")
        {
            if (int.TryParse(args[0], out var x) && int.TryParse(args[1], out var y) && int.TryParse(args[2], out var z))
                Onstage.SceneRegistry.PlayerCam.Transform.Parent.Transform.Position = new(x, y, z);
        }
    }

}