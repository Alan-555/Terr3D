using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Client;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class FreeCamera : Entity
{
    public Camera camera;

    float mouseSensitivity = 10;

    float moveSpeed = 3;
    float sprintSpeedModifier = 3;

    public FreeCamera(Scene scene, string name) : base(scene, name)
    {
        camera = AddComponent<Camera>();
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
        Move(dt);
        Turn(dt);

    }

    void Move(float dt)
    {
        Vector3 move = new();
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.S))
            move.Z = 1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.W))
            move.Z = -1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.A))
            move.X = -1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.D))
            move.X = 1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Space))
            move.Y = 1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.C))
            move.Y = -1;
        var localRight = new Vector4(1,0,0,0) * Transform.LocalMatrix;
        var localUp = new Vector4(0,1,0,0) * Transform.LocalMatrix;
        var localForward = new Vector4(0,0,1,0) * Transform.LocalMatrix;

        var moveRight = move.X * localRight.Xyz;
        var moveUp = move.Y * localUp.Xyz;
        var moveForward = move.Z * localForward.Xyz;

        float speed = Screen.Instance.KeyboardState.IsKeyDown(Keys.LeftShift) ? moveSpeed * sprintSpeedModifier : moveSpeed;

        Transform.LocalPosition += (moveRight+moveUp+moveForward) * dt * speed;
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