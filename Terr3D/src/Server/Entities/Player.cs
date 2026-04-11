using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Client;
using Terr3D.Client.Resources;
using Terr3D.Server.Components;
using Terr3D.Server.World;
using Terr3D.Utils;

namespace Terr3D.Server.Entities;


public class Player : Entity
{
    public Camera playerCamera;
    public FreeCamera freeCamera;
    public Physics physics;
    public Renderer renderer;

    float mouseSensitivity = 10;

    float acceleration = 5;
    float moveSpeed = 9.1f; //assuming 1 doom map unit is one meter
    float sprintSpeedModifier = 3;

    bool isPlayerFrozen = false;

    public static bool debugCull = false;

    public Player(Scene scene, string name) : base(scene, name)
    {
        //Spawn the camera pivot
        EmptyEntity cameraPivot = new(scene, "Player neck");
        scene.SceneRegistry.RegisterEntity(cameraPivot);
        cameraPivot.Transform.SetParent(Transform);
        cameraPivot.Transform.LocalPosition = new(0, 1.8f, 0);

        //Attach the camera component to the pivot
        playerCamera = cameraPivot.AddComponent<Camera>();
        Onstage.SceneRegistry.PlayerCam = playerCamera;

        //Spawn the mesh representation of the player
        EmptyEntity playerMesh = new(scene, "World model");
        scene.SceneRegistry.RegisterEntity(playerMesh);
        playerMesh.Transform.SetParent(Transform);
        playerMesh.Transform.LocalRotation = Quaternion.FromEulerAngles(0, MathF.PI, 0);

        //Add a renderer to the mesh
        renderer = playerMesh.AddRenderer(ResourceManager.Shaders.shaded, ResourceManager.Meshes.bambang);
        renderer.material = new ShadedMaterial()
        {
          diffuse = (1,1,1),
          specular = (0.7f,0,0.8f),
          shininess = 32


        };
        renderer.SetEnabled(false);

        //So player can move
        physics = AddComponent<Physics>();
        physics.Friction = 30;

        //Free cam feature
        freeCamera = new FreeCamera(scene, "Free cam");
        scene.SceneRegistry.RegisterEntity(freeCamera);
        freeCamera.SetEnabled(false);


    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        Onstage.SceneRegistry.Canvas.RenderLabel($"x|y|z {Transform}", 0);
        if (EngineWindow.Instance.KeyboardState.IsKeyPressed(Keys.F1))
        {
            ToggleFreeCam();
        }
        if (EngineWindow.Instance.IsKeyPressed(Keys.Escape))
        {
            EngineWindow.Instance.CursorState = CursorState.Normal;
        }
        else if (EngineWindow.Instance.IsMouseButtonPressed(MouseButton.Button1))
        {
            EngineWindow.Instance.CursorState =  CursorState.Grabbed;
        }
        if (!isPlayerFrozen)
        {
            Move(dt);
        }
        if(!isPlayerFrozen || debugCull)
            Turn(dt);

    }

    void ToggleFreeCam()
    {
        bool toEnableFreeCam = Onstage.SceneRegistry.CurrentCamera == playerCamera;
        var newCam = toEnableFreeCam ? freeCamera.camera : playerCamera;
        Onstage.SceneRegistry.CurrentCamera = newCam;
        if (toEnableFreeCam)
        {
            renderer.SetEnabled(true);
            playerCamera.SetEnabled(false);
            freeCamera.SetEnabled(true);
            isPlayerFrozen = true;
            if (!EngineWindow.Instance.KeyboardState.IsKeyDown(Keys.LeftControl))
            {
                freeCamera.Transform.Position = playerCamera.Transform.Position;
                freeCamera.Transform.Rotation = playerCamera.Transform.Rotation;
            }
        }
        else
        {
            if (EngineWindow.Instance.KeyboardState.IsKeyDown(Keys.LeftControl))
            {
                Transform.Position = freeCamera.Transform.Position;
            }
            playerCamera.SetEnabled(true);
            renderer.SetEnabled(false);
            freeCamera.SetEnabled(false);
            isPlayerFrozen = false;
        }
    }

    void Move(float dt)
    {
        Vector3 move = new();
        if (EngineWindow.Instance.KeyboardState.IsKeyDown(Keys.S))
            move.Z += 1;
        if (EngineWindow.Instance.KeyboardState.IsKeyDown(Keys.W))
            move.Z += -1;
        if (EngineWindow.Instance.KeyboardState.IsKeyDown(Keys.A))
            move.X += -1;
        if (EngineWindow.Instance.KeyboardState.IsKeyDown(Keys.D))
            move.X += 1;
        if (EngineWindow.Instance.KeyboardState.IsKeyPressed(Keys.Space))
            RequestJump(dt);
        var localRight = new Vector4(1, 0, 0, 0) * Transform.GlobalMatrix;
        var localForward = new Vector4(0, 0, 1, 0) * Transform.GlobalMatrix;

        var moveRight = move.X * localRight.Xyz;
        var moveForward = move.Z * localForward.Xyz;

        float wishSpeed = EngineWindow.Instance.KeyboardState.IsKeyDown(Keys.LeftShift) ? moveSpeed * sprintSpeedModifier : moveSpeed;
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
        var delta = EngineWindow.Instance.MouseState.Delta;
        rotateInput.X = -delta.Y;
        rotateInput.Y = -delta.X;
        Quaternion yaw = Quaternion.FromAxisAngle(Vector3.UnitY, rotateInput.Y * mouseSensitivity * dt);
        Quaternion pitch = Quaternion.FromAxisAngle(Vector3.UnitX, rotateInput.X * mouseSensitivity * dt);


        Transform.Rotation = yaw * Transform.Rotation;
        playerCamera.Transform.Rotation = playerCamera.Transform.Rotation * pitch;
        float pitchEuler = playerCamera.Transform.LocalRotation.ToEulerAngles().X;
        pitchEuler = Math.Clamp(pitchEuler, -MathF.PI / 2f, MathF.PI / 2f);
        playerCamera.Transform.LocalRotation = Quaternion.FromEulerAngles(pitchEuler, 0, 0);

        Transform.Rotation.Normalize();
    }
}