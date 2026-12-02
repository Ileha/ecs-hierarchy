using LeoECSLiteExtensions.Hierarchy.API;
using LeoECSLiteExtensions.Hierarchy.EcsGenerated;
using LeoECSLiteExtensions.Hierarchy.Services;
using UnityEngine.Scripting;
using Zenject;

namespace LeoECSLiteExtensions.Hierarchy
{
    /// <summary>
    /// Binds <see cref="HierarchyService{TKind}" /> for every kind and the factories of the package systems.
    /// </summary>
    public class HierarchyInstaller : Installer<HierarchyInstaller>
    {
        [Preserve]
        public HierarchyInstaller()
        {
        }

        public override void InstallBindings()
        {
            Container
                .Bind(typeof(IHierarchyReader<>), typeof(IHierarchyWriter<>))
                .To(typeof(HierarchyService<>))
                .AsSingle();

            LeoECSLiteExtensionsHierarchyEcsGeneratedInstaller.Install(Container);
        }
    }
}
