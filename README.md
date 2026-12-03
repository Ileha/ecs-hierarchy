# LeoECS Lite Hierarchy

Parent/child trees of entities for LeoECS Lite. No allocations, O(1) link and unlink.  
Main purpose of this package is to add transform based hierarchy for entities like unity has. See [Transform hierarchy](#transform-hierarchy). But the same approach can be re-used for other relations like squad to unit. For that the separate [kind](#tkind) needed to be created and structure [needed to be written](#write).

## Data

Every entity in a tree has `Relationship<TKind>`: links to parent, first child and siblings.
`TKind` is an empty marker struct. Each kind is a separate tree, and one entity can be in several trees.

```
        root                      root.FirstChild = c
      /  |  \                     c <-> b <-> a     (siblings, newest first)
     c   b   a                    a, b, c .Parent = root
         |
         d
```

### TKind

Simple struct, just a marker that specific entity belongs to some kind of hierarchy.

```cs
public struct TeamHierarchy { }          // your own kind
```

## Setup

```cs
HierarchyInstaller.Install(Container);   // IHierarchyReader<> / IHierarchyWriter<> for every kind
```

## Write

```cs
public MySystem(IHierarchyWriter<TeamHierarchy> team) { _team = team; }

_team.LinkAsFirstChild(squad, soldier);   // add soldier to squad
_team.MoveToParent(otherSquad, soldier);  // unlink + link
_team.UnlinkFromParent(soldier);          // soldier becomes a root, keeps its children
_team.OrphanChildren(squad);              // all children become roots
```

## Read

```cs
foreach (var child in reader.Children(entity)) { }       // direct children
foreach (var e in reader.Descendants(entity)) { }        // whole subtree, depth first
foreach (var e in reader.Ancestors(entity)) { }          // parent ... root
var root = reader.GetRoot(entity);

// Filtered: yields only matching entities, but walks through all of them
foreach (var gun in reader.Descendants<ZJInc<Weapon>>(soldier)) { }
reader.TryGetSelfOrAncestor<ZJInc<Health>>(hitCollider, out var unit);
```

Every walk has a `SelfAnd...` form that yields `entity` first.
Enumerators are structs. Unlinking the current child inside `Children` is safe; changing the tree inside `Descendants` is not.

## Transform hierarchy

`TransformHierarchy` mirrors the Unity Transform tree. The parent is the nearest parent GameObject that has an entity:

```
Transform tree                 TransformHierarchy
Soldier   (entity)             Soldier
└─ Rig    (no entity)          └─ Rifle
   └─ Hand (no entity)
      └─ Rifle (entity)
```

```cs
systems.AddFeature<HierarchyFeature>();   // keeps it in sync on re-parent
```

## Destroyed entities

Unlink entities before you destroy them. Close the system over your destroy marker:

```cs
[EcsSystemFactory(typeof(UnlinkDestroyed<TeamHierarchy>))]
public class UnlinkDestroyed<TKind>
    : UnlinkDestroyedRelationshipSystem<TKind, DestroyRequest>
    where TKind : struct
{
    public UnlinkDestroyed(
        IHierarchyWriter<TKind> hierarchy,
        IEcsFilter<ZJInc<DestroyRequest, Relationship<TKind>>> destroyed)
        : base(hierarchy, destroyed) { }
}
```

Run it before the system that destroys entities.

## Dependencies

[com.leopotam.ecslite](https://github.com/Leopotam/ecslite),
[com.alexey-developer89.leo-ecs-lite-extensions](https://gitlab.com/publicrepos3/leoecs-lite-extensions),
Zenject 9+ (the original or any Extenject build; not a package dependency, so install the one you use).
