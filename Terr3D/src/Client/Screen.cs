using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using Terr3D.Client.Resources;
using Terr3D.Server.Entities;
using Terr3D.Server.World;

namespace Terr3D.Client;

public class Screen : GameWindow
{

    public static Screen Instance => _instance ?? throw new Exception("The screen was not initialised!");
    public static Screen? _instance;

    public Scene BoundScene { get; private set; }

    private Screen(NativeWindowSettings windowSettings, Scene sceneToBind) : base(GameWindowSettings.Default, windowSettings)
    {
        _instance = this;
        BoundScene = sceneToBind;
    }

    public void ChangeScene(Scene scene)
    {
        BoundScene = scene;
    }

    public static Screen ConstructScreen(Scene sceneToBind)
    {
        var nativeWindowSettings = new NativeWindowSettings()
        {
            ClientSize = new OpenTK.Mathematics.Vector2i(800, 600),
            Title = "Triangola",
            Profile = ContextProfile.Core,
            APIVersion = new Version(3, 3),
            Flags = ContextFlags.ForwardCompatible,
            DepthBits = 24
        };

        return new Screen(nativeWindowSettings, sceneToBind);
    }


    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f); // Set background color
        GL.Enable(EnableCap.DepthTest);

        ResourceManager.InitialiseGPUResources();


        FreeCamera freeCam = new FreeCamera(BoundScene, "Free cam");


        BoundScene.SceneRegistry.RegisterEntity(freeCam);
        BoundScene.SceneRegistry.CurrentCamera = freeCam.camera;

        DebugEntity myCube = new DebugEntity(BoundScene, "Cube");
        myCube.Transform.Position += new Vector3(0, 0, -10);
        BoundScene.SceneRegistry.RegisterEntity(myCube);


    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.Disable(EnableCap.DepthTest);

        GL.Clear(ClearBufferMask.ColorBufferBit);


        BoundScene.RenderScene((float)ClientRectangle.Size.X / ClientRectangle.Size.Y);
        SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        BoundScene.UpdateScene((float)args.Time);

    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUnload()
    {
        base.OnUnload();
    }
}
