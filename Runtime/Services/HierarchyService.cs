using System;
using System.Collections.Generic;
using LeoECSLiteExtensions.ZenjectBridge.API;
using Leopotam.EcsLite;
using LeoECSLiteExtensions.Hierarchy.API;
using LeoECSLiteExtensions.Hierarchy.Components;
using LeoECSLiteExtensions.Hierarchy.Enumerators;
using Zenject;
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif

namespace LeoECSLiteExtensions.Hierarchy.Services
{
    /// <summary>
    /// Intrusive linked list over <see cref="Relationship{TKind}" />: every operation is O(1) per link and allocates nothing.
    /// </summary>
#if ENABLE_IL2CPP
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
    public sealed class HierarchyService<TKind> : IHierarchyReader<TKind>, IHierarchyWriter<TKind>
        where TKind : struct
    {
        private readonly EcsWorld _world;
        private readonly EcsPool<Relationship<TKind>> _pool;
        private readonly DiContainer _container;
        private readonly Dictionary<RuntimeTypeHandle, EcsFilter> _filters = new(new TypeHandleComparer());

        public HierarchyService(EcsWorld world, EcsPool<Relationship<TKind>> pool, DiContainer container)
        {
            _world = world;
            _pool = pool;
            _container = container;
        }

        public bool TryGetParent(int entity, out int parent)
        {
            parent = -1;

            if (!_pool.Has(entity))
            {
                return false;
            }

            ref var links = ref _pool.Get(entity);
            return HierarchyLinks.TryUnpack(_pool, _world, links.Parent, out parent);
        }

        public int GetRoot(int entity)
        {
            var root = entity;

            foreach (var ancestor in Ancestors(entity))
            {
                root = ancestor;
            }

            return root;
        }

        public int GetChildCount(int entity)
        {
            if (!_pool.Has(entity))
            {
                return 0;
            }

            ref var links = ref _pool.Get(entity);
            return links.ChildCount;
        }

        public bool TryGetFirstChild(int entity, out int child)
        {
            child = -1;

            if (!_pool.Has(entity))
            {
                return false;
            }

            ref var links = ref _pool.Get(entity);
            return HierarchyLinks.TryUnpack(_pool, _world, links.FirstChild, out child);
        }

        private bool TryGetAncestor(int entity, EcsFilter filter, out int ancestor)
        {
            foreach (var match in new AncestorEnumerator<TKind>(_pool, _world, entity, filter))
            {
                ancestor = match;
                return true;
            }

            ancestor = -1;
            return false;
        }

        public ChildEnumerator<TKind> Children(int entity) => new(_pool, _world, entity, null);

        public AncestorEnumerator<TKind> Ancestors(int entity) => new(_pool, _world, entity, null);

        public DescendantEnumerator<TKind> Descendants(int entity) => new(_pool, _world, entity, null);

        public bool TryGetSelfOrAncestor<TInc>(int entity, out int match)
            where TInc : struct, IEcsFilterInc
            => TryGetSelfOrAncestor(GetFilter<IEcsFilter<TInc>>(), entity, out match);

        public bool TryGetSelfOrAncestor<TInc, TExc>(int entity, out int match)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => TryGetSelfOrAncestor(GetFilter<IEcsFilter<TInc, TExc>>(), entity, out match);

        public bool TryGetAncestor<TInc>(int entity, out int ancestor)
            where TInc : struct, IEcsFilterInc
            => TryGetAncestor(entity, GetFilter<IEcsFilter<TInc>>(), out ancestor);

        public bool TryGetAncestor<TInc, TExc>(int entity, out int ancestor)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => TryGetAncestor(entity, GetFilter<IEcsFilter<TInc, TExc>>(), out ancestor);

        public ChildEnumerator<TKind> Children<TInc>(int entity)
            where TInc : struct, IEcsFilterInc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc>>());

        public ChildEnumerator<TKind> Children<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc, TExc>>());

        public AncestorEnumerator<TKind> Ancestors<TInc>(int entity)
            where TInc : struct, IEcsFilterInc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc>>());

        public AncestorEnumerator<TKind> Ancestors<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc, TExc>>());

        public DescendantEnumerator<TKind> Descendants<TInc>(int entity)
            where TInc : struct, IEcsFilterInc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc>>());

        public DescendantEnumerator<TKind> Descendants<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc, TExc>>());

        public ChildEnumerator<TKind> SelfAndChildren(int entity) => new(_pool, _world, entity, null, true);

        public ChildEnumerator<TKind> SelfAndChildren<TInc>(int entity)
            where TInc : struct, IEcsFilterInc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc>>(), true);

        public ChildEnumerator<TKind> SelfAndChildren<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc, TExc>>(), true);

        public AncestorEnumerator<TKind> SelfAndAncestors(int entity) => new(_pool, _world, entity, null, true);

        public AncestorEnumerator<TKind> SelfAndAncestors<TInc>(int entity)
            where TInc : struct, IEcsFilterInc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc>>(), true);

        public AncestorEnumerator<TKind> SelfAndAncestors<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc, TExc>>(), true);

        public DescendantEnumerator<TKind> SelfAndDescendants(int entity) => new(_pool, _world, entity, null, true);

        public DescendantEnumerator<TKind> SelfAndDescendants<TInc>(int entity)
            where TInc : struct, IEcsFilterInc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc>>(), true);

        public DescendantEnumerator<TKind> SelfAndDescendants<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc
            => new(_pool, _world, entity, GetFilter<IEcsFilter<TInc, TExc>>(), true);

        private bool TryGetSelfOrAncestor(EcsFilter filter, int entity, out int match)
        {
            if (HierarchyLinks.Matches(filter, entity))
            {
                match = entity;
                return true;
            }

            return TryGetAncestor(entity, filter, out match);
        }

        // Resolved on first use, then one dictionary lookup per call.
        private EcsFilter GetFilter<TFilter>()
            where TFilter : IEcsFilter
        {
            var key = typeof(TFilter).TypeHandle;

            if (_filters.TryGetValue(key, out var filter))
            {
                return filter;
            }

            filter = _container.Resolve<TFilter>().Value;
            _filters[key] = filter;

            return filter;
        }

        public void LinkAsFirstChild(int parent, int child)
        {
            // Ensure both before taking refs: an Add can resize the pool and invalidate refs.
            _pool.Ensure(parent);
            _pool.Ensure(child);

            ref var parentLinks = ref _pool.Get(parent);
            ref var childLinks = ref _pool.Get(child);

            childLinks.Parent = _world.PackEntity(parent);
            childLinks.PrevSibling = default;
            childLinks.NextSibling = parentLinks.FirstChild;

            if (HierarchyLinks.TryUnpack(_pool, _world, parentLinks.FirstChild, out var oldFirst))
            {
                ref var oldFirstLinks = ref _pool.Get(oldFirst);
                oldFirstLinks.PrevSibling = _world.PackEntity(child);
            }

            parentLinks.FirstChild = _world.PackEntity(child);
            parentLinks.ChildCount++;
        }

        public void UnlinkFromParent(int child)
        {
            if (!_pool.Has(child))
            {
                return;
            }

            ref var childLinks = ref _pool.Get(child);
            var hasParent = HierarchyLinks.TryUnpack(_pool, _world, childLinks.Parent, out var parent);

            if (HierarchyLinks.TryUnpack(_pool, _world, childLinks.PrevSibling, out var prev))
            {
                ref var prevLinks = ref _pool.Get(prev);
                prevLinks.NextSibling = childLinks.NextSibling;
            }
            else if (hasParent)
            {
                ref var parentLinks = ref _pool.Get(parent);
                parentLinks.FirstChild = childLinks.NextSibling;
            }

            if (HierarchyLinks.TryUnpack(_pool, _world, childLinks.NextSibling, out var next))
            {
                ref var nextLinks = ref _pool.Get(next);
                nextLinks.PrevSibling = childLinks.PrevSibling;
            }

            if (hasParent)
            {
                ref var parentLinks = ref _pool.Get(parent);
                parentLinks.ChildCount--;
            }

            childLinks.Parent = default;
            childLinks.PrevSibling = default;
            childLinks.NextSibling = default;
        }

        public void OrphanChildren(int parent)
        {
            if (!_pool.Has(parent))
            {
                return;
            }

            foreach (var child in Children(parent))
            {
                ref var childLinks = ref _pool.Get(child);
                childLinks.Parent = default;
                childLinks.PrevSibling = default;
                childLinks.NextSibling = default;
            }

            ref var parentLinks = ref _pool.Get(parent);
            parentLinks.FirstChild = default;
            parentLinks.ChildCount = 0;
        }

        // Unity's class library may lack IEquatable<RuntimeTypeHandle>; the default comparer would then box on every lookup.
        private sealed class TypeHandleComparer : IEqualityComparer<RuntimeTypeHandle>
        {
            public bool Equals(RuntimeTypeHandle x, RuntimeTypeHandle y) => x.Equals(y);

            public int GetHashCode(RuntimeTypeHandle handle) => handle.GetHashCode();
        }
    }
}