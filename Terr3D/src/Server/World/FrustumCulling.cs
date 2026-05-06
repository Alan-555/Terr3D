using System.Runtime.CompilerServices;
using OpenTK.Mathematics;
using Terr3D.Server.Shared;
using Terr3D.Server.Components;
using Terr3D.Server.Entities;

namespace Terr3D.Server.World;


public static class FrustumCulling
{
    static Vector3 _chunkHalfExtents;

    public static QuadTreeNode ConstructForTerrain(WorldSpawn worldSpawn)
    {
        int numChunks = worldSpawn.TerrainEntities.Count;

        _chunkHalfExtents = new Vector3(worldSpawn.TerrainSize / MathF.Sqrt(numChunks)) * 0.5f;
        _chunkHalfExtents.Y = 0;

        int depth = (int)Math.Log(numChunks, 4); //assuming numChunks is divisible by four
        var halfSize = worldSpawn.TerrainSize / 2;
        var rootVolume = new Volume(Vector3.Zero, new(halfSize));
        return ConstructForTerrain(worldSpawn, rootVolume, depth);
    }

    private static QuadTreeNode ConstructForTerrain(WorldSpawn worldSpawn, Volume volume, int depth)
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

        node.children[0] = ConstructForTerrain(worldSpawn, quadrant1, depth - 1);
        node.children[1] = ConstructForTerrain(worldSpawn, quadrant2, depth - 1);
        node.children[2] = ConstructForTerrain(worldSpawn, quadrant3, depth - 1);
        node.children[3] = ConstructForTerrain(worldSpawn, quadrant4, depth - 1);

        return node;

    }
}



public class QuadTreeNode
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