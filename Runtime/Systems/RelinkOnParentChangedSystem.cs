using LeoECSLiteExtensions.Attributes;
using LeoECSLiteExtensions.Hierarchy.API;
using LeoECSLiteExtensions.UnityIntegration.API.Registry;
using LeoECSLiteExtensions.UnityIntegration.ECSBridge2UnityComponents.Core;
using LeoECSLiteExtensions.ZenjectBridge;
using LeoECSLiteExtensions.ZenjectBridge.API;
using Leopotam.EcsLite;
using LeoECSLiteExtensions.Hierarchy.Components;
using LeoECSLiteExtensions.Hierarchy.Markers;
using UnityEngine;

namespace LeoECSLiteExtensions.Hierarchy.Systems
{
    /// <summary>
    /// Moves each entity with <see cref="ParentChangedEvent" /> to the child list of its nearest parent entity.
    /// </summary>
    [EcsSystemFactory]
    public class RelinkOnParentChangedSystem : IEcsRunSystem
    {
        private readonly IUnityObject2EcsEntityLookup _lookup;
        private readonly IEcsFilter<ZJInc<ParentChangedEvent, TransformComponent>> _changed;
        private readonly IHierarchyWriter<TransformHierarchy> _hierarchy;

        public RelinkOnParentChangedSystem(
            IUnityObject2EcsEntityLookup lookup,
            IEcsFilter<ZJInc<ParentChangedEvent, TransformComponent>> changed,
            IHierarchyWriter<TransformHierarchy> hierarchy)
        {
            _lookup = lookup;
            _changed = changed;
            _hierarchy = hierarchy;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var child in _changed)
            {
                ref var transform = ref _changed.Pools.Inc2.Get(child);

                if (transform.Transform == null)
                {
                    continue;
                }

                _hierarchy.UnlinkFromParent(child);

                if (TryGetParentEntity(transform.Transform, out var parent))
                {
                    _hierarchy.LinkAsFirstChild(parent, child);
                }
            }
        }

        private bool TryGetParentEntity(Transform transform, out int parent)
        {
            for (var current = transform.parent; current != null; current = current.parent)
            {
                if (_lookup.TryGetEntity(current, out _, out parent))
                {
                    return true;
                }
            }

            parent = -1;
            return false;
        }
    }
}
