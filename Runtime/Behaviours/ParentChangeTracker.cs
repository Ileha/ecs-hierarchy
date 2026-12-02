using LeoECSLiteExtensions;
using LeoECSLiteExtensions.UnityIntegration.API.Registry;
using Leopotam.EcsLite;
using LeoECSLiteExtensions.Hierarchy.Components;
using UnityEngine;
using Zenject;

namespace LeoECSLiteExtensions.Hierarchy.Behaviours
{
    /// <summary>
    /// Turns Unity's parent change callback into a <see cref="ParentChangedEvent" />.
    /// Added at runtime by <see cref="Systems.TrackParentChangesSystem" />, not authored in prefabs.
    /// </summary>
    public class ParentChangeTracker : MonoBehaviour
    {
        [Inject] private readonly IUnityObject2EcsEntityLookup _lookup;
        [Inject] private readonly EcsPool<ParentChangedEvent> _parentChangedPool;

        // Unity calls it when a direct or an indirect parent changes.
        private void OnTransformParentChanged()
        {
            if (!_lookup.TryGetEntity(gameObject, out _, out var entity))
            {
                return;
            }

            _parentChangedPool.Ensure(entity);
        }
    }
}
