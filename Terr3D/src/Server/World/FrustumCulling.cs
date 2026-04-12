using System.Runtime.CompilerServices;
using OpenTK.Mathematics;
using Terr3D.Server.Shared;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;

namespace Terr3D.Server.World;


public class FrustumCulling(Worldspawn worldSpawn)
{
    readonly Worldspawn worldSpawn = worldSpawn;
    QuadTreeNode rootNode;

    Vector3 chunkHalfExtents;

    public void Construct()
    {
        int numChunks = worldSpawn.TerrainEntities.Count;

        chunkHalfExtents = new Vector3(worldSpawn.TerrainSize / MathF.Sqrt(numChunks)) * 0.5f;
        chunkHalfExtents.Y = 0;

        int depth = (int)Math.Log(numChunks, 4); //assuming numChunks is divisible by four
        var halfSize = worldSpawn.TerrainSize / 2;
        var rootVolume = new Volume(Vector3.Zero, new(halfSize));
        rootNode = Construct(rootVolume, depth);
    }

    private QuadTreeNode Construct(Volume volume, int depth)
    {
        if (depth <= 0)
        {
            //this is a leaf node. Let's find the terrain chunk and other objects here
            var chunk = worldSpawn.GetTerrainEntityAt(volume.Position.X, volume.Position.Z);
            float minHeight = chunk.minHeight;
            float maxHeight = chunk.maxHeight;

            //now we find all intersecting models
            List<Renderer> models = [];
            foreach (var model in worldSpawn.ModelEntities)
            {
                if (model.Renderer.staticBoundingBox.IntersectsInfHeight(volume))
                {
                    //we found one. Also, update the max/min heights
                    models.Add(model.Renderer);
                    if (model.Renderer.staticBoundingBox.MinPoint.Y < minHeight)
                        minHeight = model.Renderer.staticBoundingBox.MinPoint.Y;
                    if (model.Renderer.staticBoundingBox.MaxPoint.Y > maxHeight)
                        maxHeight = model.Renderer.staticBoundingBox.MaxPoint.Y;
                }
            }

            //calculate the height data
            var halfHeight = (maxHeight - minHeight) / 2f;
            float y = minHeight + halfHeight;


            volume.Position.Y = y;
            volume.HalfExtents.Y = halfHeight;

            //return the leaf
            return new(volume, [chunk.components.OfType<Renderer>().First(), .. models]);
            //throw new Exception($"No chunk found for volume {volume}");
        }

        var node = new QuadTreeNode(volume);

        //split into quadrants
        var quarterExtents = volume.HalfExtents / 2;

        float left = volume.Position.X - quarterExtents.X;
        float right = volume.Position.X + quarterExtents.X;
        float far = volume.Position.Z - quarterExtents.Z;
        float near = volume.Position.Z + quarterExtents.Z;

        var quadrant1 = new Volume(new(left, 0, far), quarterExtents);
        var quadrant2 = new Volume(new(right, 0, far), quarterExtents);
        var quadrant3 = new Volume(new(left, 0, near), quarterExtents);
        var quadrant4 = new Volume(new(right, 0, near), quarterExtents);

        node.children[0] = Construct(quadrant1, depth - 1);
        node.children[1] = Construct(quadrant2, depth - 1);
        node.children[2] = Construct(quadrant3, depth - 1);
        node.children[3] = Construct(quadrant4, depth - 1);

        return node;

    }


    public Renderer[] GetVisibleStaticRenderers(Camera camera)
    {
        List<Renderer> renderers = new();
        FindVisibleStaticRenderers(camera, renderers, rootNode);
        return renderers.ToArray();
    }

    void FindVisibleStaticRenderers(Camera camera, List<Renderer> renderers, QuadTreeNode node)
    {
        var classification = ClassifyVisibility(camera, node.volume);
        if (classification == Visibility.NONE)
        {
            //do not bother searching further. Cull this entire node
            return;
        }
        if (classification == Visibility.FULL)
        {
            //we can see the whole sub-tree. Do not bother checking further
            AddAllLeafs(renderers, node);
            return;
        }

        //if it is a leaf there's no further subdivision
        if (node.isLeaf)
        {
            AddAllLeafs(renderers, node);
            return;
        }

        //we are not sure. Keep searching

        foreach (var child in node.children)
        {
            FindVisibleStaticRenderers(camera, renderers, child);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void AddAllLeafs(List<Renderer> renderers, QuadTreeNode node)
    {
        if (node.isLeaf)
        {
            renderers.AddRange(node.renderers!);
            return;
        }

        foreach (var child in node.children)
        {
            AddAllLeafs(renderers, child);
        }

    }

    /// <summary>
    /// Determines whether a volume is a) fully in camera's frustum, b) partially or c) not at all
    /// </summary>
    /// <param name="camera">The camera</param>
    /// <param name="volume">The volume to test visibility for</param>
    /// <returns>The classification</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    Visibility ClassifyVisibility(Camera camera, Volume volume)
    {
        Matrix4 vp = camera.ViewMatrix * camera.ProjectionMatrix;

        //Gribb-Hartmann method
        Vector4[] planes = new Vector4[6];

        //Left
        planes[0] = new Vector4(vp.M14 + vp.M11, vp.M24 + vp.M21, vp.M34 + vp.M31, vp.M44 + vp.M41).Normalized();
        //Right
        planes[1] = new Vector4(vp.M14 - vp.M11, vp.M24 - vp.M21, vp.M34 - vp.M31, vp.M44 - vp.M41).Normalized();
        //Bottom
        planes[2] = new Vector4(vp.M14 + vp.M12, vp.M24 + vp.M22, vp.M34 + vp.M32, vp.M44 + vp.M42).Normalized();
        //Top
        planes[3] = new Vector4(vp.M14 - vp.M12, vp.M24 - vp.M22, vp.M34 - vp.M32, vp.M44 - vp.M42).Normalized();
        //Near
        planes[4] = new Vector4(vp.M14 + vp.M13, vp.M24 + vp.M23, vp.M34 + vp.M33, vp.M44 + vp.M43).Normalized();
        //Far
        planes[5] = new Vector4(vp.M14 - vp.M13, vp.M24 - vp.M23, vp.M34 - vp.M33, vp.M44 - vp.M43).Normalized();


        //Assume full visibility
        Visibility result = Visibility.FULL;
        Vector3 min = volume.MinPoint;
        Vector3 max = volume.MaxPoint;

        //Check all planes
        for (int i = 0; i < 6; i++)
        {
            Vector4 plane = planes[i];
            Vector3 normal = plane.Xyz;

            Vector3 maxPoint;
            maxPoint.X = normal.X >= 0 ? max.X : min.X;
            maxPoint.Y = normal.Y >= 0 ? max.Y : min.Y;
            maxPoint.Z = normal.Z >= 0 ? max.Z : min.Z;

            Vector3 minPoint;
            minPoint.X = normal.X >= 0 ? min.X : max.X;
            minPoint.Y = normal.Y >= 0 ? min.Y : max.Y;
            minPoint.Z = normal.Z >= 0 ? min.Z : max.Z;

            if (Vector3.Dot(normal, maxPoint) + plane.W < 0)
            {
                return Visibility.NONE;
            }

            if (Vector3.Dot(normal, minPoint) + plane.W < 0)
            {
                result = Visibility.PARTIAL;
            }
        }

        return result;
    }

}

enum Visibility
{
    FULL,
    PARTIAL,
    NONE
}


class QuadTreeNode
{

    public readonly Volume volume;
    public readonly QuadTreeNode[] children = new QuadTreeNode[4];
    public readonly Renderer[]? renderers = null;
    public readonly bool isLeaf;

    public QuadTreeNode(Volume volume)
    {
        this.volume = volume;
        isLeaf = false;
        children = new QuadTreeNode[4];
    }

    public QuadTreeNode(Volume volume, Renderer[] renderers)
    {
        this.volume = volume;
        isLeaf = true;
        this.renderers = renderers;
    }

}