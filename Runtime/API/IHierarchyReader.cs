using LeoECSLiteExtensions.Hierarchy.Enumerators;
using LeoECSLiteExtensions.ZenjectBridge.API;

namespace LeoECSLiteExtensions.Hierarchy.API
{
    /// <summary>
    /// Read access to the <typeparamref name="TKind" /> entity hierarchy.
    /// The enumerators are structs: use them in <c>foreach</c>, they allocate nothing.
    /// A filter (generic forms) yields only the entities it has; the walk still passes through the others.
    /// </summary>
    public interface IHierarchyReader<TKind>
        where TKind : struct
    {
        /// <summary>The top entity of the chain; <paramref name="entity" /> itself when it has no parent.</summary>
        int GetRoot(int entity);

        bool TryGetParent(int entity, out int parent);

        int GetChildCount(int entity);

        /// <summary>The newest child. Handy for kinds that keep at most one child.</summary>
        bool TryGetFirstChild(int entity, out int child);

        bool TryGetAncestor<TInc>(int entity, out int ancestor)
            where TInc : struct, IEcsFilterInc;

        bool TryGetAncestor<TInc, TExc>(int entity, out int ancestor)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        /// <summary><paramref name="entity" /> itself when the filter has it, otherwise the nearest matching ancestor.</summary>
        bool TryGetSelfOrAncestor<TInc>(int entity, out int match)
            where TInc : struct, IEcsFilterInc;

        bool TryGetSelfOrAncestor<TInc, TExc>(int entity, out int match)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        #region NotSelf

        /// <summary>Direct children, newest first. Unlinking the current child inside the loop is safe.</summary>
        ChildEnumerator<TKind> Children(int entity);

        ChildEnumerator<TKind> Children<TInc>(int entity)
            where TInc : struct, IEcsFilterInc;

        ChildEnumerator<TKind> Children<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        /// <summary>Parent, grandparent, … up to the root. Does not include <paramref name="entity" />.</summary>
        AncestorEnumerator<TKind> Ancestors(int entity);

        AncestorEnumerator<TKind> Ancestors<TInc>(int entity)
            where TInc : struct, IEcsFilterInc;

        AncestorEnumerator<TKind> Ancestors<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        /// <summary>
        /// All entities below <paramref name="entity" />, depth first. Does not include <paramref name="entity" />.
        /// Do not change the hierarchy inside the loop.
        /// </summary>
        DescendantEnumerator<TKind> Descendants(int entity);

        DescendantEnumerator<TKind> Descendants<TInc>(int entity)
            where TInc : struct, IEcsFilterInc;

        DescendantEnumerator<TKind> Descendants<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        #endregion

        #region WithSelf

        /// <summary><paramref name="entity" />, then its direct children, newest first.</summary>
        ChildEnumerator<TKind> SelfAndChildren(int entity);

        ChildEnumerator<TKind> SelfAndChildren<TInc>(int entity)
            where TInc : struct, IEcsFilterInc;

        ChildEnumerator<TKind> SelfAndChildren<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        /// <summary><paramref name="entity" />, parent, grandparent, … up to the root.</summary>
        AncestorEnumerator<TKind> SelfAndAncestors(int entity);

        AncestorEnumerator<TKind> SelfAndAncestors<TInc>(int entity)
            where TInc : struct, IEcsFilterInc;

        AncestorEnumerator<TKind> SelfAndAncestors<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        /// <summary>
        /// <paramref name="entity" />, then all entities below it, depth first.
        /// Do not change the hierarchy inside the loop.
        /// </summary>
        DescendantEnumerator<TKind> SelfAndDescendants(int entity);

        DescendantEnumerator<TKind> SelfAndDescendants<TInc>(int entity)
            where TInc : struct, IEcsFilterInc;

        DescendantEnumerator<TKind> SelfAndDescendants<TInc, TExc>(int entity)
            where TInc : struct, IEcsFilterInc
            where TExc : struct, IEcsFilterExc;

        #endregion
    }
}
