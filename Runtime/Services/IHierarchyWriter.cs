namespace LeoECSLiteExtensions.Hierarchy.Services
{
    /// <summary>
    /// Changes the <typeparamref name="TKind" /> entity hierarchy. Only the feature that owns the kind and the destroy
    /// flow use it; other code reads through <see cref="API.IHierarchyReader{TKind}" />.
    /// </summary>
    public interface IHierarchyWriter<TKind>
        where TKind : struct
    {
        /// <summary>Puts <paramref name="child" /> at the head of the child list of <paramref name="parent" />, O(1).</summary>
        void LinkAsFirstChild(int parent, int child);

        /// <summary>Removes <paramref name="child" /> from the child list of its parent, O(1). Keeps its own children.</summary>
        void UnlinkFromParent(int child);

        /// <summary>Detaches all children of <paramref name="parent" />: they become roots.</summary>
        void OrphanChildren(int parent);
    }
}
