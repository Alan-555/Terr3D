using System.Globalization;
using System.Reflection;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Server.Modules;

public class DebugConsole
{

    Scene scene;

    public DebugConsole(Scene scene)
    {
        this.scene = scene;
    }

    public string? RunCommand(string command, params string[] args)
    {
        var method = GetCommand(command);
        if (method == null)
        {
            Diagnostics.Error($"Command {command} not found");
            return null;
        }

        try
        {
            var convertedArgs = ProcessParameters(method, args);
            return method.Invoke(this, convertedArgs)?.ToString();
        }
        catch (Exception ex)
        {
            Diagnostics.Error($"Exception running the command.\n{ex.Message}");
            return "\\e" + ex.Message;
        }


    }

    private MethodInfo? GetCommand(string command)
    {
        return GetType().GetMethods().FirstOrDefault(m => m.GetCustomAttribute<ConsoleCommandAttribute>()?.Names.Contains(command) ?? false);
    }

    private object[] ProcessParameters(MethodInfo method, string[] args)
    {
        var parameters = method.GetParameters();
        object[] result = new object[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            result[i] = Convert.ChangeType(args[i], parameters[i].ParameterType, CultureInfo.InvariantCulture);
        }

        return result;
    }

    [ConsoleCommand("tp", "Teleports player to desired coordinates")]
    public void PlayerTP(float x, float y, float z)
    {
        scene.SceneRegistry.PlayerCam.Transform.Parent!.Transform.Position = new(x, y, z);
    }

    [ConsoleCommand("plrCull")]
    public void DebugPlayerCull()
    {
        scene.SceneRegistry.Worldspawn.debugCulling = !scene.SceneRegistry.Worldspawn.debugCulling;
    }

    [ConsoleCommand("echo", "Echoes")]
    public string Echo(string str)
    {
        return str;
    }

    [ConsoleCommand(["exit", "quit", "term"], "Stops the engine")]
    public string EngineQuit()
    {
        Environment.Exit(0);
        return "Bye :3";
    }

    [ConsoleCommand(["help", "?"], "Gets help for the supplied command")]
    public string ConsoleHelp(string cmd)
    {
        var method = GetCommand(cmd);
        if (method == null)
        {
            return "Command not known";
        }

        return method.GetCustomAttribute<ConsoleCommandAttribute>()!.Description;
    }

    [ConsoleCommand(["list", "commands"], "Lists all commands")]
    public string ConsoleListCommands()
    {
        var methods = GetType().GetMethods().Select(m => m.GetCustomAttribute<ConsoleCommandAttribute>()!).Where(m => m != null);
        if (methods == null)
        {
            return "Commands not known";
        }

        var str = "";
        foreach (var method in methods)
        {
            str += $"{string.Join(',',method.Names)} -> {method.Description}\n";
        }
        return str;
    }
}


[AttributeUsage(AttributeTargets.Method)]
class ConsoleCommandAttribute : Attribute
{
    public string[] Names { get; }
    public string Description { get; }

    public ConsoleCommandAttribute(string name, string description = "")
    {
        Names = [name];
        Description = description;
    }

    public ConsoleCommandAttribute(string[] nameAndAliases, string description = "")
    {
        Names = nameAndAliases;
        Description = description;
    }
}