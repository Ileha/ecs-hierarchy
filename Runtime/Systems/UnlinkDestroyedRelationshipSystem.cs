using LeoECSLiteExtensions.Hierarchy.API;
using LeoECSLiteExtensions.Hierarchy.Components;
using LeoECSLiteExtensions.Hierarchy.Services;
using LeoECSLiteExtensions.ZenjectBridge;
using LeoECSLiteExtensions.ZenjectBridge.API;
using Leopotam.EcsLite;

namespace LeoECSLiteExtensions.Hierarchy.Systems
{
    /// <summary>
    /// Takes entities marked with <typeparamref name="TDestroyMarker" /> out of the hierarchy, so no live entity links to them.
    /// The package does not know the game kinds: bind closed types in the game.
    /// </summary>
    public class UnlinkDestroyedRelationshipSystem<TKind, TDestroyMarker> : IEcsRunSystem
        where TKind : struct
        where TDestroyMarker : struct
    {
        private readonly IHierarchyWriter<TKind> _hierarchy;
        private readonly IEcsFilter<ZJInc<TDestroyMarker, Relationship<TKind>>> _destroyed;

        public UnlinkDestroyedRelationshipSystem(
            IHierarchyWriter<TKind> hierarchy,
            IEcsFilter<ZJInc<TDestroyMarker, Relationship<TKind>>> destroyed)
        {
            _hierarchy = hierarchy;
            _destroyed = destroyed;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _destroyed)
            {
                _hierarchy.UnlinkFromParent(entity);
                _hierarchy.OrphanChildren(entity);
            }
        }
    }
}
