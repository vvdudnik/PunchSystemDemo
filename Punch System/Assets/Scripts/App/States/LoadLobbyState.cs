using App.Infrastructure.StateMachine;
using App.UI;
using App.UI.Factory;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Infrastructure.States
{
    public class LoadLobbyState : IPayloadedState<string>
    {
        private readonly IStateMachine _stateMachine;
        private readonly IUIFactory _uiFactory;
        private readonly SceneLoader _sceneLoader;

        public LoadLobbyState(IStateMachine stateMachine, IUIFactory uiFactory, SceneLoader sceneLoader)
        {
            _stateMachine = stateMachine;
            _uiFactory = uiFactory;
            _sceneLoader = sceneLoader;
        }

        public void Enter(string sceneName)
        {
            LoadLobbyScene(sceneName).Forget();
        }

        private async  UniTask LoadLobbyScene(string sceneName)
        {
            await _sceneLoader.LoadAsync(sceneName, OnLoaded);
        }

        public void Exit()
        {
        }

        private void OnLoaded()
        {
            InitializeUI();
            _stateMachine.Enter<LobbyLoopState>();
        }

        private void InitializeUI()
        {
            InitUIRoot();
            InitLobbyMainMenu();
        }
        
        private void InitUIRoot()
        {
            _uiFactory.CreateUIRoot();
        }

        private void InitLobbyMainMenu()
        {
             _uiFactory.CreateLobbyMainMenu();
        }
        
        public class Factory : PlaceholderFactory<LoadLobbyState>
        {
        }
    }
}