using Terr3D.Client;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D;
class Program
{
    static void Main()
    {
        //first prepare our scene
        var scene = new Scene();
        Diagnostics.Info("Initialising client...");
        //init the client window
        InitClient(()=>InitRest(scene));
    }

    static void InitClient(Action OnGpuReady)
    {
        var screen = Client.EngineWindow.ConstructScreen(OnGpuReady);
        screen.Run();
    }

    static void InitRest(Scene scene)
    {
        //once client and GL context is ready, we initialise the rest
        scene.InitWorld();
        scene.InitDebugScene();

        EngineWindow.Instance.ChangeScene(scene);
        Diagnostics.Info("Loading done.");
    }
}