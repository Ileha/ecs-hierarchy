using LeoECSLiteExtensions.DiSystems;
using LeoECSLiteExtensions.Features;
using LeoECSLiteExtensions.Hierarchy.Components;
using LeoECSLiteExtensions.Hierarchy.Markers;
using LeoECSLiteExtensions.Hierarchy.Systems;

namespace LeoECSLiteExtensions.Hierarchy
{
    /// <summary>
    /// Keeps <see cref="Relationship{TKind}" /> of <see cref="TransformHierarchy" /> in sync with the Transform hierarchy of the entities.
    /// </summary>
    public sealed class HierarchyFeature : EcsFeature
    {
        public override void Build(IEcsDiSystems systems)
        {
            systems
                .Add<TrackParentChangesSystem>()
                .Add<RelinkOnParentChangedSystem>()
                // A request: raised by the tracker at any moment of the frame, so cleared right after its consumer.
                .DelHere<ParentChangedEvent>();
        }
    }
}
