using LeoECSLiteExtensions.Hierarchy.API;

namespace LeoECSLiteExtensions.Hierarchy.Extensions
{
    public static class HierarchyWriterExtensions
    {
        /// <summary>
        /// Unlinks <paramref name="child" /> from its current parent, then links it as the first child of
        /// <paramref name="parent" />, O(1). <see cref="IHierarchyWriter{TKind}.LinkAsFirstChild" /> alone would
        /// leave the child in the old parent's list too.
        /// </summary>
        public static void MoveToParent<TKind>(this IHierarchyWriter<TKind> writer, int parent, int child)
            where TKind : struct
        {
            writer.UnlinkFromParent(child);
            writer.LinkAsFirstChild(parent, child);
        }
    }
}
