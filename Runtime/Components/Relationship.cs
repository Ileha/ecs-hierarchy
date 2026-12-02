using LeoECSLiteExtensions.Hierarchy.API;
using LeoECSLiteExtensions.Hierarchy.Markers;
using Leopotam.EcsLite;

namespace LeoECSLiteExtensions.Hierarchy.Components
{
    /// <summary>
    /// Intrusive linked list of entities. <typeparamref name="TKind" /> is a marker struct that names the hierarchy
    /// (e.g. <see cref="TransformHierarchy" />): each kind is a separate tree, and an entity can be in several.
    /// Change it only through <see cref="IHierarchyWriter{TKind}" />.
    /// </summary>
    public struct Relationship<TKind>
        where TKind : struct
    {
        public EcsPackedEntity Parent;
        public EcsPackedEntity FirstChild;
        public EcsPackedEntity PrevSibling;
        public EcsPackedEntity NextSibling;
        public int ChildCount;
    }
}
