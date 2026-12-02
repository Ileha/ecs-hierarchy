using LeoECSLiteExtensions.Hierarchy.Components;

namespace LeoECSLiteExtensions.Hierarchy.Markers
{
    /// <summary>
    /// Kind of <see cref="Relationship{TKind}" /> built from the Transform hierarchy: the parent is the
    /// nearest parent GameObject that has its own entity. Kept in sync by HierarchyFeature.
    /// </summary>
    public struct TransformHierarchy
    {
    }
}
