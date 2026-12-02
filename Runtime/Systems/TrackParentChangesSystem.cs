using LeoECSLiteExtensions;
using LeoECSLiteExtensions.Attributes;
using LeoECSLiteExtensions.UnityIntegration.ECSBridge2UnityComponents.Core;
using LeoECSLiteExtensions.ZenjectBridge;
using LeoECSLiteExtensions.ZenjectBridge.API;
using Leopotam.EcsLite;
using LeoECSLiteExtensions.Hierarchy.Behaviours;
using LeoECSLiteExtensions.Hierarchy.Components;
using Zenject;

namespace LeoECSLiteExtensions.Hierarchy.Systems
{
    /// <summary>
    /// Adds a <see cref="ParentChangeTracker" /> to the GameObject of each new entity and asks for its first link.
    /// </summary>
    [EcsSystemFactory]
    public class TrackParentChangesSystem : IEcsRunSystem
    {
        private readonly IInstantiator _instantiator;
        private readonly IEcsFilter<ZJInc<TransformComponent>, ZJExc<ParentChangeTracked>> _untracked;
        private readonly EcsPool<ParentChangedEvent> _parentChangedPool;

        public TrackParentChangesSystem(
            IInstantiator instantiator,
            IEcsFilter<ZJInc<TransformComponent>, ZJExc<ParentChangeTracked>> untracked,
            EcsPool<ParentChangedEvent> parentChangedPool)
        {
            _instantiator = instantiator;
            _untracked = untracked;
            _parentChangedPool = parentChangedPool;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var entity in _untracked)
            {
                ref var transform = ref _untracked.Pools.Inc1.Get(entity);

                if (transform.Transform == null)
                {
                    continue;
                }

                var gameObject = transform.Transform.gameObject;

                // A pooled GameObject keeps its tracker when it gets a new entity.
                if (!gameObject.TryGetComponent<ParentChangeTracker>(out _))
                {
                    _instantiator.InstantiateComponent<ParentChangeTracker>(gameObject);
                }

                _untracked.ExcPools.Exc1.Add(entity);

                // The parent did not change, but a new entity is not linked yet.
                _parentChangedPool.Ensure(entity);
            }
        }
    }
}
