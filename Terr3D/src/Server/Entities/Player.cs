using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class Player : Entity
{
    public Camera playerCamera;
    public FreeCamera freeCamera;
    public Physics physics;
    public Renderer renderer;

    float mouseSensitivity = 10;

    float acceleration = 5;
    float moveSpeed = 2;
    float sprintSpeedModifier = 3;

    bool isPlayerFrozen = false;

    public Player(Scene scene, string name) : base(scene, name)
    {
        playerCamera = AddComponent<Camera>();
        physics = AddComponent<Physics>();


        freeCamera = new FreeCamera(scene, "Free cam");
        scene.SceneRegistry.RegisterEntity(freeCamera);
        freeCamera.SetEnabled(false);

        renderer = AddComponent<Renderer>();
        renderer.ShaderProgramID = ResourceManager.Shaders.unlitFog;
        renderer.mesh = ResourceManager.Meshes.bambang;
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        if (Screen.Instance.KeyboardState.IsKeyPressed(Keys.F1))
        {
            ToggleFreeCam();
        }
        if(isPlayerFrozen) return;
        Move(dt);
        Turn(dt);

    }

    void ToggleFreeCam()
    {
        bool toEnableFreeCam = Onstage.SceneRegistry.CurrentCamera == playerCamera;
        var newCam = toEnableFreeCam ? freeCamera.camera : playerCamera;
        Onstage.SceneRegistry.CurrentCamera = newCam;
        if (toEnableFreeCam)
        {
            freeCamera.SetEnabled(true);
            isPlayerFrozen = true;
        }
        else
        {
            freeCamera.SetEnabled(false);
            isPlayerFrozen = false;
        }
    }

    void Move(float dt)
    {
        Vector3 move = new();
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.S))
            move.Z += 1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.W))
            move.Z += -1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.A))
            move.X += -1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.D))
            move.X += 1;
        if (Screen.Instance.KeyboardState.IsKeyPressed(Keys.Space))
            RequestJump(dt);
        var localRight = new Vector4(1, 0, 0, 0) * Transform.LocalMatrix;
        var localForward = new Vector4(0, 0, 1, 0) * Transform.LocalMatrix;

        var moveRight = move.X * localRight.Xyz;
        var moveForward = move.Z * localForward.Xyz;

        float wishSpeed = Screen.Instance.KeyboardState.IsKeyDown(Keys.LeftShift) ? moveSpeed * sprintSpeedModifier : moveSpeed;
        var wishDir = moveRight + moveForward;
        if (wishDir.Length == 0)
        {
            return;
        }
        wishDir.Normalize();

        Accelerate(wishDir, wishSpeed, dt);
    }

    void RequestJump(float dt)
    {
        if (physics.IsGrounded)
            physics.Push(new Vector3(0, 5f, 0));
    }

    void Accelerate(Vector3 wishDir, float wishSpeed, float dt)
    {
        float actualWishDirSize = Vector3.Dot(physics.Velocity, wishDir);

        float speedToAdd = wishSpeed - actualWishDirSize;

        if (speedToAdd <= 0) return;

        float accelSpeed = MathF.Min(acceleration * dt * wishSpeed, speedToAdd);

        physics.Push(new(wishDir.X * accelSpeed, 0, wishDir.Z * accelSpeed));
    }

    void Turn(float dt)
    {

        Vector3 rotateInput = new();



        if (Screen.Instance.IsMouseButtonDown(MouseButton.Button1))
        {
            Screen.Instance.CursorState = CursorState.Grabbed;
            var delta = Screen.Instance.MouseState.Delta;
            rotateInput.X -= delta.Y;
            rotateInput.Y -= delta.X;
        }
        else
            Screen.Instance.CursorState = CursorState.Normal;



        Quaternion yaw = Quaternion.FromAxisAngle(Vector3.UnitY, rotateInput.Y * mouseSensitivity * dt);
        Quaternion pitch = Quaternion.FromAxisAngle(Vector3.UnitX, rotateInput.X * mouseSensitivity * dt);


        Transform.LocalRotation = yaw * Transform.LocalRotation * pitch;

        Transform.LocalRotation.Normalize();
    }
}