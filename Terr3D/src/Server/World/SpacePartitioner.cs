using System.Runtime.CompilerServices;
using OpenTK.Mathematics;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;
using Terr3D.Server.Shared;

namespace Terr3D.Server.World;


public class SpacePartitioner
{

    readonly QuadTreeNode _rootNode;

    public SpacePartitioner(WorldSpawn worldSpawn)
    {
        _rootNode = FrustumCulling.ConstructForTerrain(worldSpawn);
    }


    public Renderer[] QueryFrustum(Camera camera)
    {
        List<Renderer> renderers = new();
        QueryFrustum(camera, renderers, _rootNode);
        return [.. renderers];
    }

    public Volume[] QueryCollision(Volume queryVolume)
    {
        List<Volume> volumes = new();
        QueryCollision(queryVolume, volumes, _rootNode);
        return [..volumes];
    }

    public void QueryCollision(Volume queryVolume, List<Volume> results, QuadTreeNode node)
    {
        //Skip this sub-tree entirely
        if (!node.volume.Intersects(queryVolume))
            return;

        //If it is a leaf, check collision with all of them
        if (node.isLeaf)
        {
            foreach (var r in node.renderers)
            {
                if (r.staticBoundingBox.Intersects(queryVolume))
                    results.Add(r.staticBoundingBox);
            }
            return;
        }

        //Descend the tree
        foreach (var child in node.children)
        {
            QueryCollision(queryVolume, results, child);
        }
    }

    void QueryFrustum(Camera camera, List<Renderer> renderers, QuadTreeNode node)
    {
        var classification = ClassifyVisibilityForFrustum(camera, node.volume);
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
            QueryFrustum(camera, renderers, child);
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
    Visibility ClassifyVisibilityForFrustum(Camera camera, Volume volume)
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