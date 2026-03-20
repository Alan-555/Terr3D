using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Terr3D.Client;
using Terr3D.Server.Components;
using Terr3D.Server.World;

namespace Terr3D.Server.Entities;


public class FreeCamera : Entity
{
    public Camera camera;

    public FreeCamera(Scene scene, string name) : base(scene, name)
    {
        camera = AddComponent<Camera>();
    }

    public override void OnUpdate(float dt)
    {
        base.OnUpdate(dt);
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
        var localRight = new Vector4(1,0,0,0) * Transform.ModelMatrix;
        var localUp = new Vector4(0,1,0,0) * Transform.ModelMatrix;
        var localForward = new Vector4(0,0,1,0) * Transform.ModelMatrix;

        var moveRight = move.X * localRight.Xyz;
        var moveUp = move.Y * localUp.Xyz;
        var moveForward = move.Z * localForward.Xyz;

        Transform.Position += (moveRight+moveUp+moveForward) * dt;

        Vector3 rotateInput = new();
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Left)) rotateInput.Y = 1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Right)) rotateInput.Y = -1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Up)) rotateInput.X = 1;
        if (Screen.Instance.KeyboardState.IsKeyDown(Keys.Down)) rotateInput.X = -1;


        if (Screen.Instance.IsMouseButtonDown(MouseButton.Button1))
        {
            var delta = Screen.Instance.MouseState.Delta;
            rotateInput.X -= delta.Y;
            rotateInput.Y -= delta.X;
        }


        float speed = 3.0f;


        Quaternion yaw = Quaternion.FromAxisAngle(Vector3.UnitY, rotateInput.Y * speed * dt);
        Quaternion pitch = Quaternion.FromAxisAngle(Vector3.UnitX, rotateInput.X * speed * dt);


        Transform.Rotation = yaw * Transform.Rotation * pitch;

        Transform.Rotation.Normalize();
    }
}