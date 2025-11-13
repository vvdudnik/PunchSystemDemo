using App.Infrastructure.AssetManagement;
using App.Levels.Factories;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace App.Logic.DI
{
    public class RoundSceneInstaller : MonoInstaller<RoundSceneInstaller>
    {
        public GameObject VRToolSetPrefab;
        
        [Header("Audio")]
        public AudioClip BackgroundClip;

        public override void InstallBindings()
        {
            Container.Bind<IObjectRegistryService>().To<ObjectRegistryService>().AsSingle().NonLazy();
            Container.Bind<IObjectFactoryService>().To<ObjectFactoryService>().AsSingle().NonLazy();
            Container
                .BindInterfacesAndSelfTo<CharacterService>()
                .AsSingle()
                .NonLazy();
            
            Container
                .BindInterfacesAndSelfTo<GlobalAudioService>()
                .AsSingle()
                .WithArguments(BackgroundClip)
                .NonLazy();
            
            var position01 = new Vector3(-0.31f, -1.08f, 0.5f);
            var position02 = new Vector3(-2.3f, -1.08f, -6.7f);
            var vrGameObject = Container.InstantiatePrefab(VRToolSetPrefab);
            vrGameObject.transform.position = position01;
            Container.InjectGameObject(vrGameObject);

            var heroCharacter = vrGameObject.GetComponentInChildren<CharacterBehaviour>();
            heroCharacter.Setup();
            heroCharacter.Deploy();

            Container.Bind<CharacterBehaviour>().FromInstance(heroCharacter);


        }
    }
}