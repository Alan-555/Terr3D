using Terr3D.Server.World;

namespace Terr3D;
class Program
{
    static void Main()
    {
        var scene = new Scene();
        var screen = Client.Screen.ConstructScreen(scene);
        screen.Run();
    }
}