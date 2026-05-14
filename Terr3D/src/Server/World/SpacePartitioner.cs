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


    public List<Renderer> QueryFrustum(Matrix4 viewProjMatrix)
    {
        List<Renderer> renderers = new();
        QueryFrustum(viewProjMatrix, renderers, _rootNode);
        return renderers;
    }

    public Collider[] QueryCollision(Volume_AABB queryVolume)
    {
        List<Collider> colliders = new();
        QueryCollision(queryVolume, colliders, _rootNode);
        return [..colliders];
    }

    void QueryFrustum(Matrix4 viewProjMatrix, List<Renderer> renderers, QuadTreeNode node)
    {
        var classification = Volume_AABB.ClassifyVisibilityForFrustum(viewProjMatrix, node.volume);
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
            QueryFrustum(viewProjMatrix, renderers, child);
        }
    }

    

    public void QueryCollision(Volume_AABB queryVolume, List<Collider> results, QuadTreeNode node)
    {
        //Skip this sub-tree entirely
        if (!node.volume.Intersects(queryVolume))
            return;

        //If it is a leaf, check collision with all of them
        if (node.isLeaf)
        {
            foreach (var c in node.colliders!)
            {
                if (c.Intersects(queryVolume))
                    results.Add(c);
            }
            return;
        }

        //Descend the tree
        foreach (var child in node.children)
        {
            QueryCollision(queryVolume, results, child);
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

    
}

