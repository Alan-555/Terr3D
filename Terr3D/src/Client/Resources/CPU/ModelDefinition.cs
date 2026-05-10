using YamlDotNet.Serialization;


namespace Terr3D.Client.Resources;

public class ModelDefinition
{
    [YamlMember(Alias = "name")]
    public string Name { get; set; }


    [YamlMember(Alias = "mesh")]
    public string MeshPath { get; set; }


    [YamlMember(Alias = "properties")]
    public EntityProperties Properties { get; set; }



    [YamlMember(Alias = "colliders")]
    public List<ColliderDefinition> Colliders { get; set; }
}

public class EntityProperties
{
    [YamlMember(Alias = "is_static")]
    public bool IsStatic { get; set; }
}

public class ColliderDefinition
{
    [YamlMember(Alias = "type")]
    public string Type { get; set; }

    [YamlMember(Alias = "center")]
    public List<float> Center { get; set; }

    [YamlMember(Alias = "half_extents")]
    public List<float> HalfExtents { get; set; }
}