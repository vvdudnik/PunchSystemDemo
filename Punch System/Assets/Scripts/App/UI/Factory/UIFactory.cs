using System;
using App.Infrastructure.AssetManagement;
using App.Infrastructure.StateMachine;
using UnityEngine;

namespace App.UI.Factory
{
    class UIFactory : IUIFactory
    {
        private readonly IAssetProvider _assets;
        private readonly IStateMachine _stateMachine;

        private Transform _uiRoot;

        public UIFactory(IAssetProvider assets, IStateMachine stateMachine)
        {
            _assets = assets;
            _stateMachine = stateMachine;
        }


        public void CreateLobbyMainMenu()
        {
            //throw new NotImplementedException();
        }

        void IUIFactory.CreateUIRoot()
        {
            //throw new NotImplementedException();
        }
    }
}