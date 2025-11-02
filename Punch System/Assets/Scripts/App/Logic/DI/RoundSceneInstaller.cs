using App.Infrastructure.AssetManagement;
using App.Levels.Factories;
using Zenject;

namespace App.Logic.DI
{
    public class RoundSceneInstaller : MonoInstaller<RoundSceneInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IObjectRegistryService>().To<ObjectRegistryService>().AsSingle().NonLazy();
            Container.Bind<IObjectFactoryService>().To<ObjectFactoryService>().AsSingle().NonLazy();
        }
    }
}