namespace Terr3D.Server.Components;

public class CubeRenderer : Component
{
    public int VaoID { get; set; }
    public int ShaderProgramID { get; set; }
    public int VertexCount => 36; 

    
}