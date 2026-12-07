#nullable enable
using System.Runtime.CompilerServices;
using LeoECSLiteExtensions.Hierarchy.Components;
using Leopotam.EcsLite;
#if ENABLE_IL2CPP
using Unity.IL2CPP.CompilerServices;
#endif

namespace LeoECSLiteExtensions.Hierarchy.Enumerators
{
    public struct ChildEnumerator<TKind>
        where TKind : struct
    {
        private readonly EcsPool<Relationship<TKind>> _pool;
        private readonly EcsWorld _world;
        private readonly EcsFilter? _filter;
        private EcsPackedEntity _next;
        private int _self;

        internal ChildEnumerator(EcsPool<Relationship<TKind>> pool, EcsWorld world, int parent, EcsFilter? filter,
            bool includeSelf = false)
        {
            _self = includeSelf ? parent : -1;
            _pool = pool;
            _world = world;
            _filter = filter;
            _next = default;
            Current = -1;

            if (pool.Has(parent))
            {
                ref var links = ref pool.Get(parent);
                _next = links.FirstChild;
            }
        }

        public int Current { get; private set; }

        public ChildEnumerator<TKind> GetEnumerator() => this;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#if ENABLE_IL2CPP
        [Il2CppSetOption(Option.NullChecks, false)]
        [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
        public bool MoveNext()
        {
            if (HierarchyLinks.TryTakeSelf(ref _self, _filter, out var self))
            {
                Current = self;
                return true;
            }

            while (HierarchyLinks.TryUnpack(_pool, _world, _next, out var child))
            {
                // Read ahead, so unlinking Current inside the loop does not stop the walk.
                ref var links = ref _pool.Get(child);
                _next = links.NextSibling;

                if (HierarchyLinks.Matches(_filter, child))
                {
                    Current = child;
                    return true;
                }
            }

            return false;
        }
    }

    public struct AncestorEnumerator<TKind>
        where TKind : struct
    {
        private readonly EcsPool<Relationship<TKind>> _pool;
        private readonly EcsWorld _world;
        private readonly EcsFilter? _filter;
        private EcsPackedEntity _next;
        private int _self;

        internal AncestorEnumerator(EcsPool<Relationship<TKind>> pool, EcsWorld world, int entity, EcsFilter? filter,
            bool includeSelf = false)
        {
            _self = includeSelf ? entity : -1;
            _pool = pool;
            _world = world;
            _filter = filter;
            _next = default;
            Current = -1;

            if (pool.Has(entity))
            {
                ref var links = ref pool.Get(entity);
                _next = links.Parent;
            }
        }

        public int Current { get; private set; }

        public AncestorEnumerator<TKind> GetEnumerator() => this;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#if ENABLE_IL2CPP
        [Il2CppSetOption(Option.NullChecks, false)]
        [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
        public bool MoveNext()
        {
            if (HierarchyLinks.TryTakeSelf(ref _self, _filter, out var self))
            {
                Current = self;
                return true;
            }

            while (HierarchyLinks.TryUnpack(_pool, _world, _next, out var parent))
            {
                ref var links = ref _pool.Get(parent);
                _next = links.Parent;

                if (HierarchyLinks.Matches(_filter, parent))
                {
                    Current = parent;
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>
    /// Preorder walk over the links (first child, next sibling, back up through parents): no stack, no allocations.
    /// </summary>
    public struct DescendantEnumerator<TKind>
        where TKind : struct
    {
        private readonly EcsPool<Relationship<TKind>> _pool;
        private readonly EcsWorld _world;
        private readonly int _root;
        private readonly EcsFilter? _filter;
        private bool _started;
        private int _self;

        internal DescendantEnumerator(EcsPool<Relationship<TKind>> pool, EcsWorld world, int root, EcsFilter? filter,
            bool includeSelf = false)
        {
            _self = includeSelf ? root : -1;
            _pool = pool;
            _world = world;
            _root = root;
            _filter = filter;
            _started = false;
            Current = -1;
        }

        public int Current { get; private set; }

        public DescendantEnumerator<TKind> GetEnumerator() => this;

#if ENABLE_IL2CPP
        [Il2CppSetOption(Option.NullChecks, false)]
        [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
        public bool MoveNext()
        {
            if (HierarchyLinks.TryTakeSelf(ref _self, _filter, out var self))
            {
                Current = self;
                return true;
            }

            // Entities that do not match are still walked through: their subtrees may match.
            while (TryAdvance())
            {
                if (HierarchyLinks.Matches(_filter, Current))
                {
                    return true;
                }
            }

            return false;
        }

#if ENABLE_IL2CPP
        [Il2CppSetOption(Option.NullChecks, false)]
        [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
        private bool TryAdvance()
        {
            if (!_started)
            {
                _started = true;
                return TryStep(_root, out var first) && Set(first);
            }

            if (TryStep(Current, out var child))
            {
                return Set(child);
            }

            for (var node = Current; node != _root;)
            {
                ref var links = ref _pool.Get(node);

                if (HierarchyLinks.TryUnpack(_pool, _world, links.NextSibling, out var sibling))
                {
                    return Set(sibling);
                }

                if (!HierarchyLinks.TryUnpack(_pool, _world, links.Parent, out node))
                {
                    return false;
                }
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#if ENABLE_IL2CPP
        [Il2CppSetOption(Option.NullChecks, false)]
        [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
        private bool TryStep(int entity, out int firstChild)
        {
            firstChild = -1;

            if (!_pool.Has(entity))
            {
                return false;
            }

            ref var links = ref _pool.Get(entity);

            // Most walked nodes are leaves: skip unpacking their empty FirstChild.
            return links.ChildCount > 0
                && HierarchyLinks.TryUnpack(_pool, _world, links.FirstChild, out firstChild);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private bool Set(int entity)
        {
            Current = entity;
            return true;
        }
    }

#if ENABLE_IL2CPP
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
#endif
    internal static class HierarchyLinks
    {
        /// <summary>A link counts only when the entity is alive and still in the hierarchy.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryUnpack<TKind>(EcsPool<Relationship<TKind>> pool, EcsWorld world, in EcsPackedEntity link, out int entity)
            where TKind : struct
        {
            return link.Unpack(world, out entity) && pool.Has(entity);
        }

        /// <summary>Yields the pending self entity once, when the filter has it.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryTakeSelf(ref int self, EcsFilter? filter, out int entity)
        {
            entity = self;
            self = -1;
            return entity != -1 && Matches(filter, entity);
        }

        /// <summary>No filter matches every entity.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool Matches(EcsFilter? filter, int entity)
        {
            return filter == null || filter.Has(entity);
        }
    }
}
