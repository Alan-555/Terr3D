using Terr3D.Client;
using Terr3D.Server.World;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Utils;

namespace Terr3D;
class Program
{
    static void Main()
    {
        var scene = new Scene();
        Diagnostics.Info("Initialising client...");
        InitClient(()=>InitRest(scene));
    }

    static void InitClient(Action OnGpuReady)
    {
        var screen = Client.EngineWindow.ConstructScreen(OnGpuReady);
        screen.Run();
    }

    static void InitRest(Scene scene)
    {
        scene.InitWorld();
        scene.InitDebugScene();

        EngineWindow.Instance.ChangeScene(scene);
        Diagnostics.Info("Loading done.");
    }
}