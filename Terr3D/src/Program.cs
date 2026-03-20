using Terr3D.Client;
using Terr3D.Server.World;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Terr3D;
class Program
{
    static void Main()
    {
        var scene = new Scene();
        GLFW.SetErrorCallback((ErrorCode error, string description) =>
{
    Console.WriteLine($"\n[FATAL GLFW ERROR {error}]: {description}\n");
});

// 2. Force GLFW to initialize right now. 
// If it's going to fail, it will fail safely here and print the reason.
if (!GLFW.Init())
{
    Console.WriteLine("GLFW completely failed to initialize.");
    return; // Exit gracefully
}
        InitClient(()=>InitRest(scene));
    }

    static void InitClient(Action OnGpuReady)
    {
        var screen = Client.Screen.ConstructScreen(OnGpuReady);
        screen.Run();
    }

    static void InitRest(Scene scene)
    {
        scene.InitDebugScene();

        Screen.Instance.ChangeScene(scene);
    }
}