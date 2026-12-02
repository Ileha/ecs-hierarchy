using System;
using System.Collections.Generic;
using LeoECSLiteExtensions.ZenjectBridge;
using LeoECSLiteExtensions.ZenjectBridge.API;
using Leopotam.EcsLite;
using LeoECSLiteExtensions.Hierarchy.API;
using LeoECSLiteExtensions.Hierarchy.Components;
using LeoECSLiteExtensions.Hierarchy.Enumerators;
using LeoECSLiteExtensions.Hierarchy.Extensions;
using LeoECSLiteExtensions.Hierarchy.Markers;
using LeoECSLiteExtensions.Hierarchy.Services;
using NUnit.Framework;
using Zenject;

namespace LeoECSLiteExtensions.Hierarchy.Tests
{
    public sealed class HierarchyServiceTests
    {
        private EcsWorld _world;
        private HierarchyService<TransformHierarchy> _service;
        private int _root;
        private int _a;
        private int _b;
        private int _c;
        private IEcsFilter _marked;

        private struct Marker
        {
        }

        private struct OtherKind
        {
        }

        // root ─┬─ a ── c        marked: root, b, c
        //       └─ b
        [SetUp]
        public void SetUp()
        {
            _world = new EcsWorld();
            var container = new DiContainer();
            _service = new HierarchyService<TransformHierarchy>(_world, _world.GetPool<Relationship<TransformHierarchy>>(), container);

            _root = _world.NewEntity();
            _a = _world.NewEntity();
            _b = _world.NewEntity();
            _c = _world.NewEntity();

            _service.LinkAsFirstChild(_root, _a);
            _service.LinkAsFirstChild(_root, _b);
            _service.LinkAsFirstChild(_a, _c);

            _marked = new ZJFilter<ZJInc<Marker>>(_world, new ZJInc<Marker>(_world));
            container.Bind<IEcsFilter<ZJInc<Marker>>>().FromInstance((IEcsFilter<ZJInc<Marker>>)_marked);
            var markerPool = _world.GetPool<Marker>();
            markerPool.Add(_root);
            markerPool.Add(_b);
            markerPool.Add(_c);
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
        }

        [Test]
        public void Link_BuildsChildrenAncestorsAndDescendants()
        {
            CollectionAssert.AreEqual(new[] { _b, _a }, Children(_root));
            CollectionAssert.AreEqual(new[] { _b, _a, _c }, Descendants(_root));
            CollectionAssert.AreEqual(new[] { _a, _root }, Ancestors(_c));
            Assert.AreEqual(2, _service.GetChildCount(_root));
            Assert.AreEqual(_root, _service.GetRoot(_c));
            Assert.AreEqual(_root, _service.GetRoot(_root));
        }

        [Test]
        public void MoveToParent_UnlinksFromOldParentFirst()
        {
            _service.MoveToParent(_b, _c);

            CollectionAssert.AreEqual(Array.Empty<int>(), Children(_a));
            CollectionAssert.AreEqual(new[] { _c }, Children(_b));
            Assert.IsTrue(_service.TryGetParent(_c, out var parent));
            Assert.AreEqual(_b, parent);
            Assert.AreEqual(0, _service.GetChildCount(_a));
        }

        [Test]
        public void TryGetFirstChild_ReturnsNewestChild()
        {
            Assert.IsTrue(_service.TryGetFirstChild(_root, out var first));
            Assert.AreEqual(_b, first);
            Assert.IsFalse(_service.TryGetFirstChild(_c, out _));
        }

        [Test]
        public void Unlink_KeepsOwnChildrenAndFixesSiblings()
        {
            _service.UnlinkFromParent(_a);

            CollectionAssert.AreEqual(new[] { _b }, Children(_root));
            Assert.AreEqual(1, _service.GetChildCount(_root));
            Assert.IsFalse(_service.TryGetParent(_a, out _));
            CollectionAssert.AreEqual(new[] { _a }, Ancestors(_c));
        }

        [Test]
        public void OrphanChildren_MakesChildrenRoots()
        {
            _service.OrphanChildren(_root);

            CollectionAssert.IsEmpty(Children(_root));
            Assert.AreEqual(0, _service.GetChildCount(_root));
            Assert.IsFalse(_service.TryGetParent(_a, out _));
            Assert.IsFalse(_service.TryGetParent(_b, out _));
            CollectionAssert.AreEqual(new[] { _c }, Children(_a));
        }

        [Test]
        public void DestroyedChild_EndsTheWalkInsteadOfThrowing()
        {
            _world.DelEntity(_a);

            CollectionAssert.AreEqual(new[] { _b }, Children(_root));
        }

        [Test]
        public void Kinds_AreIndependentTrees()
        {
            var other = new HierarchyService<OtherKind>(_world, _world.GetPool<Relationship<OtherKind>>(), new DiContainer());

            other.LinkAsFirstChild(_c, _root);

            Assert.IsTrue(other.TryGetParent(_root, out var otherParent));
            Assert.AreEqual(_c, otherParent);
            Assert.IsFalse(_service.TryGetParent(_root, out _));
            Assert.AreEqual(0, _service.GetChildCount(_c));
            CollectionAssert.AreEqual(new[] { _b, _a }, Children(_root));
        }

        [Test]
        public void Filter_YieldsOnlyMatchesButWalksThroughOthers()
        {
            CollectionAssert.AreEqual(new[] { _b }, Collect(_service.Children<ZJInc<Marker>>(_root)));
            CollectionAssert.AreEqual(new[] { _b, _c }, Collect(_service.Descendants<ZJInc<Marker>>(_root)));
            CollectionAssert.AreEqual(new[] { _root }, Collect(_service.Ancestors<ZJInc<Marker>>(_c)));

            Assert.IsTrue(_service.TryGetAncestor<ZJInc<Marker>>(_c, out var ancestor));
            Assert.AreEqual(_root, ancestor);
            Assert.IsFalse(_service.TryGetAncestor<ZJInc<Marker>>(_root, out _));
        }

        [Test]
        public void GenericTryGetAncestor_FindsNearestMatch()
        {
            Assert.IsTrue(_service.TryGetAncestor<ZJInc<Marker>>(_c, out var ancestor));
            Assert.AreEqual(_root, ancestor);
        }

        [Test]
        public void TryGetSelfOrAncestor_PrefersSelfThenNearestAncestor()
        {
            Assert.IsTrue(_service.TryGetSelfOrAncestor<ZJInc<Marker>>(_c, out var self));
            Assert.AreEqual(_c, self);

            Assert.IsTrue(_service.TryGetSelfOrAncestor<ZJInc<Marker>>(_a, out var ancestor));
            Assert.AreEqual(_root, ancestor);
        }

        [Test]
        public void SelfAnd_YieldsSelfFirstWhenItMatches()
        {
            CollectionAssert.AreEqual(new[] { _root, _b, _a }, Collect(_service.SelfAndChildren(_root)));
            CollectionAssert.AreEqual(new[] { _c, _a, _root }, Collect(_service.SelfAndAncestors(_c)));
            CollectionAssert.AreEqual(new[] { _root, _b, _a, _c }, Collect(_service.SelfAndDescendants(_root)));

            CollectionAssert.AreEqual(new[] { _c }, Collect(_service.SelfAndChildren<ZJInc<Marker>>(_a)));
            CollectionAssert.AreEqual(new[] { _c, _root }, Collect(_service.SelfAndAncestors<ZJInc<Marker>>(_c)));
            CollectionAssert.AreEqual(new[] { _c }, Collect(_service.SelfAndDescendants<ZJInc<Marker>>(_a)));
        }

        [Test]
        public void Enumerators_DoNotAllocate()
        {
            IHierarchyReader<TransformHierarchy> reader = _service;
            var sum = Walk(reader); // warm up JIT and the filter cache

            var before = GC.GetAllocatedBytesForCurrentThread();
            sum += Walk(reader);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.AreEqual(0, allocated);
            Assert.Greater(sum, 0);
        }

        private int Walk(IHierarchyReader<TransformHierarchy> reader)
        {
            var sum = 0;

            foreach (var child in reader.Children(_root))
            {
                sum += child;
            }

            foreach (var ancestor in reader.Ancestors(_c))
            {
                sum += ancestor;
            }

            foreach (var descendant in reader.Descendants(_root))
            {
                sum += descendant;
            }

            foreach (var child in reader.Children<ZJInc<Marker>>(_root))
            {
                sum += child;
            }

            foreach (var ancestor in reader.Ancestors<ZJInc<Marker>>(_c))
            {
                sum += ancestor;
            }

            foreach (var descendant in reader.Descendants<ZJInc<Marker>>(_root))
            {
                sum += descendant;
            }

            return sum;
        }

        private static List<int> Collect(DescendantEnumerator<TransformHierarchy> enumerator)
        {
            var result = new List<int>();

            foreach (var entity in enumerator)
            {
                result.Add(entity);
            }

            return result;
        }

        private static List<int> Collect(AncestorEnumerator<TransformHierarchy> enumerator)
        {
            var result = new List<int>();

            foreach (var entity in enumerator)
            {
                result.Add(entity);
            }

            return result;
        }

        private static List<int> Collect(ChildEnumerator<TransformHierarchy> enumerator)
        {
            var result = new List<int>();

            foreach (var entity in enumerator)
            {
                result.Add(entity);
            }

            return result;
        }

        private List<int> Children(int entity)
        {
            var result = new List<int>();

            foreach (var child in _service.Children(entity))
            {
                result.Add(child);
            }

            return result;
        }

        private List<int> Ancestors(int entity)
        {
            var result = new List<int>();

            foreach (var ancestor in _service.Ancestors(entity))
            {
                result.Add(ancestor);
            }

            return result;
        }

        private List<int> Descendants(int entity)
        {
            var result = new List<int>();

            foreach (var descendant in _service.Descendants(entity))
            {
                result.Add(descendant);
            }

            return result;
        }
    }
}
