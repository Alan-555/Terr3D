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

    public DateTime _startTime = DateTime.Now;

    public static float Time => (float)(DateTime.Now - Instance._startTime).TotalSeconds;

    public Scene? BoundScene { get; private set; }

    Action? OnGpuReady;

    private Screen(NativeWindowSettings windowSettings) : base(GameWindowSettings.Default, windowSettings)
    {
        _instance = this;
    }

    public void ChangeScene(Scene scene)
    {
        BoundScene = scene;
    }

    public static Screen ConstructScreen(Action onGpuReady)
    {
        var nativeWindowSettings = new NativeWindowSettings()
        {
            ClientSize = new Vector2i(800, 600),
            Title = "Triangola",
            Profile = ContextProfile.Core,
            APIVersion = new Version(3, 3),
            Flags = ContextFlags.ForwardCompatible,
            DepthBits = 24
        };

        return new Screen(nativeWindowSettings)
        {
            OnGpuReady = onGpuReady
        };
    }


    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f); // Set background color
        GL.Enable(EnableCap.DepthTest);
        GL.Enable(EnableCap.CullFace);

        ResourceManager.InitialiseGPUResources();
        OnGpuReady?.Invoke();
    }
    float _fpsUpdateTimer = 1;
    public float FPS = 0;

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);

        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        for(int i = 0; i < 1; i++)
        BoundScene?.RenderScene();
        SwapBuffers();
    }
    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        float dt = MathF.Min((float)args.Time, 1); //cap the time to avoid overshooting. The game is maxing at 1 FPS anyway...
        FPS = FPS * 0.9f + (1f / dt) * 0.1f;
        _fpsUpdateTimer -= dt;
        if (_fpsUpdateTimer <= 0)
        {
            _fpsUpdateTimer = 1;
            Title = $"FPS: {FPS}";
        }
        BoundScene?.UpdateScene(dt);

    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, e.Width, e.Height);
        BoundScene.SceneRegistry.CurrentCamera.UpdateAspect(ClientSize.X , ClientSize.Y);
    }

    protected override void OnUnload()
    {
        base.OnUnload();
    }
}
