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
            if (ex.InnerException != null)
                ex = ex.InnerException;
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
        List<object> result = new();

        for (int i = 0; i < parameters.Length; i++)
        {
            if(parameters[i].ParameterType == typeof(object[]))
            {
                //args
                result.Add((object[])args[i..]);
                break;
            }
            result.Add(Convert.ChangeType(args[i], parameters[i].ParameterType, CultureInfo.InvariantCulture));
        }

        return [.. result];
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

    [ConsoleCommand("ent_remove", "Kills the specified entity")]
    public void SceneKill(string name)
    {
        var ent = scene.SceneRegistry.entities.FirstOrDefault(e => e.Name == name);
        if (ent != null)
            ent.Destroy();
        else
            throw new Exception("Entity not found");
    }

    [ConsoleCommand("ent_dump", "Dumps all entities")]
    public string SceneEntDump()
    {
        string ret = "";
        foreach (var entity in scene.SceneRegistry.entities)
        {
            ret += entity.ToString() + "\n";
        }

        return ret;
    }

    [ConsoleCommand("ent_create", "Creates a new entity")]
    public string SceneEntNew(string name, params object[] args)
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        Type baseType = typeof(Entities.Entity);

        // Find the first type that is a class, not abstract, and is a subclass of baseType
        var derivedType = assembly.GetTypes()
            .FirstOrDefault(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(baseType) && t.Name == name);

        if (derivedType != null)
        {
            args = [scene, ..args];
            object? instance = Activator.CreateInstance(derivedType, args) ?? throw new Exception("Instance is null");
            var ent = (Entities.Entity)instance;
            scene.SceneRegistry.RegisterEntity(ent);
            return "yay";
        }

        throw new Exception("No such entity");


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
            str += $"{string.Join(',', method.Names)} -> {method.Description}\n";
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