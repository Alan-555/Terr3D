using System.Data;
using System.Globalization;
using System.Reflection;
using OpenTK.Mathematics;
using Terr3D.Client;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Server.Modules;


/// <summary>
/// Handles the execution of console commands
/// </summary>
public class DebugConsole
{

    Scene scene;

    public DebugConsole(Scene scene)
    {
        this.scene = scene;
    }

    /// <summary>
    /// Runs the command and the args
    /// </summary>
    /// <param name="command">The commands</param>
    /// <param name="args">The args array</param>
    /// <returns><Command output or null if none/returns>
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
            if (parameters[i].IsOptional && args.Length <= i)
            {
                result.Add(parameters[i].DefaultValue!);
                continue;
            }
            if (parameters[i].ParameterType == typeof(object[]))
            {
                //args
                result.Add((object[])args[i..]);
                break;
            }
            result.Add(Convert.ChangeType(args[i], parameters[i].ParameterType, CultureInfo.InvariantCulture));
        }

        return [.. result];
    }

    public Type[] GetAllClassesOf<T>()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        Type baseType = typeof(T);

        return [..assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(baseType))];
    }

    public Entities.Entity? GetEntity(string name)
    {
        return scene.SceneRegistry.Entities.FirstOrDefault(e => e.Name == name);
    }

    [ConsoleCommand("tp", "Teleports player to desired coordinates")]
    public void PlayerTP(float x, float y, float z)
    {
        scene.SceneRegistry.PlayerCam.Transform.Parent!.Transform.Position = new(x, y, z);
    }

    [ConsoleCommand("dmg", "Damage to player")]
    public void PlrHurt(float d)
    {
        scene.SceneRegistry.LocalPlayer.DamagePlr(d);
    }

    [ConsoleCommand("plrCull")]
    public void DebugPlayerCull()
    {
        scene.SceneRegistry.Worldspawn.debugCulling = !scene.SceneRegistry.Worldspawn.debugCulling;
        Player.debugCull = !Player.debugCull;
    }

    [ConsoleCommand("phybox", "Spawns a physics box")]
    public void DebugSpawnBox()
    {
        var box = new Entities.DebugEntity(scene, "box" + (int)EngineWindow.Time, Client.Resources.ResourceManager.Meshes[Client.Resources.ResRegistry.Meshes.Cube], false);
        box.Transform.Position = scene.SceneRegistry.PlayerCam.Transform.Position + (0, 10, 0);
        var p = box.AddComponent<Components.Physics>();
        p.Collider = box.AddComponent(new AABB_Collider(new Vector3(1, 1, 1), default));
        (new Entities.DebugDrawWireframe(scene, "box wire", p.Collider, false)).Transform.SetParent(box.Transform);
    }

    [ConsoleCommand("boids", "Spawns the desired amount of boids in the desired radius")]
    public void DebugSpawnBoids(int num, int radius)
    {
        scene.SceneRegistry.Worldspawn.boidManager.SpawnBoids(num, radius);
    }

    [ConsoleCommand("env_fog", "Change the fog density")]
    public void EnvFog(float density)
    {
        scene.SceneRegistry.EnvWeather.SetFogDensity(density);
    }

    [ConsoleCommand("env_strike", "Trigger a lighting")]
    public void EnvLightning(float mag)
    {
        scene.SceneRegistry.EnvWeather.TriggerLighting(mag);
    }

    [ConsoleCommand("env_storm_start", "Starts a storm")]
    public void EnvStormStart(float coolDown)
    {
        scene.SceneRegistry.EnvWeather.StartStorm(coolDown);
    }

    
    [ConsoleCommand("env_storm_end", "Ends a storm")]
    public void EnvStromEnd()
    {
        scene.SceneRegistry.EnvWeather.StopStorm();
    }

    [ConsoleCommand("ent_remove", "Kills the specified entity")]
    public void SceneKill(string name)
    {
        var ent = GetEntity(name) ?? throw new("Entity not found");
        ent.Destroy();
    }

    [ConsoleCommand("ent_tp", "Teleports an entity to a specified location")]
    public void SceneTp(string entName, float x, float y, float z)
    {
        var ent = GetEntity(entName) ?? throw new("Entity not found");
        ent.Transform.Position = (x, y, z);
    }


    [ConsoleCommand("ent_dump", "Dumps all dynamic/static entities")]
    public string SceneEntDump(bool reqStatic = false)
    {
        string ret = "";
        foreach (var entity in scene.SceneRegistry.Entities)
        {
            if (reqStatic && !entity.IsStatic || !reqStatic && entity.IsStatic) continue;
            ret += entity.ToString() + "\n";
        }

        return ret;
    }

    [ConsoleCommand("ent_parent", "Sets the parent of an entity")]
    public string EntParentTo(string child, string parent)
    {
        var otherEnt = GetEntity(parent) ?? throw new("Entity not found");
        var targetEnt = GetEntity(child) ?? throw new("Entity not found");
        targetEnt.Transform.SetParent(otherEnt.Transform);

        return "";
    }

    [ConsoleCommand("classlist", "Dumps all Entity classes")]
    public string EntityList()
    {
        var entTypes = GetAllClassesOf<Entities.Entity>();
        string ret = "";
        foreach (var entity in entTypes)
        {
            ret += entity.Name + "\n";
        }

        return ret;
    }

    [ConsoleCommand("classlistc", "Dumps all Component classes")]
    public string ComponentList()
    {
        var compTypes = GetAllClassesOf<Components.Component>();
        string ret = "";
        foreach (var entity in compTypes)
        {
            ret += entity.Name + "\n";
        }

        return ret;
    }

    [ConsoleCommand("ent_create", "Creates a new entity")]
    public void SceneEntNew(string name, params object[] args)
    {
        var entType = GetAllClassesOf<Entities.Entity>().FirstOrDefault(t => t.Name == name);

        if (entType != null)
        {
            args = [scene, .. args];
            object? instance = Activator.CreateInstance(entType, args) ?? throw new Exception("Instance is null");
            return;
        }

        throw new Exception("No such entity");


    }

    [ConsoleCommand("ent_bind", "Attaches a new component to an entity")]
    public void SceneNewComponent(string entName, string classname, params object[] args)
    {
        var compType = GetAllClassesOf<Components.Component>().FirstOrDefault(t => t.Name == classname);
        var entity = GetEntity(entName) ?? throw new("Entity not found");
        if (compType != null)
        {
            object? instance = Activator.CreateInstance(compType, args) ?? throw new Exception("Instance is null");
            var comp = (Components.Component)instance;
            var addCmpMethod = typeof(Entities.Entity).GetMethod("AddComponent")!.MakeGenericMethod(compType);

            addCmpMethod.Invoke(entity, null);
            return;
        }

        throw new Exception("No such component");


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

    [ConsoleCommand(["sceneNew"], "Creates a new scene")]
    public string SceneNew()
    {
        scene.DestroyScene();
        Program.DebugNewScene();
        return "";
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