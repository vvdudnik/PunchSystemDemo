using System;
using App.Infrastructure.AssetManagement.Registries;
using App.Levels.Factories;
using App.Logic.DI;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.Logic
{
    public class CharacterService : IInitializable, IDisposable
    {
        private readonly Vector3 _snowmanSpawnPoint = new Vector3(-2f, 0.5f, -6.9f);
        private readonly IObjectFactoryService _objectFactoryService;
        private CharacterBehaviour _snowman;
        

        public CharacterService(IObjectFactoryService objectFactoryService)
        {
            _objectFactoryService = objectFactoryService;
        }

        public void Initialize()
        {
            _objectFactoryService.CreateInteractableObject(ObjectsId.Snowman, behaviour =>
            {
                if (behaviour is CharacterBehaviour snowman)
                {
                    InitializeCharacter(_snowmanSpawnPoint, snowman);
                }
                else
                {
                    Debug.LogError($"character service :: wrong behaviour type {behaviour}");
                }
            });
        }

        private void InitializeCharacter(Vector3 snowmanSpawnPoint, CharacterBehaviour snowman)
        {
            snowman.transform.position = snowmanSpawnPoint;
            snowman.Setup();
            snowman.Deploy();
            _snowman = snowman;
        }
        
        public void Dispose()
        {
            if (_snowman != null)
            {
                _objectFactoryService.DestroyObject(_snowman);
                _snowman = null;
            }
        }
    }
}