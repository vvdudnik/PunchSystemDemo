using App.Infrastructure.StateMachine;
using Cysharp.Threading.Tasks;
using Zenject;

namespace App.Infrastructure.States
{
    public class LoadActionState : IPayloadedState<SceneData>
    {
        private readonly IStateMachine _stateMachine;
        private readonly SceneLoader _sceneLoader;
        private SceneData _sceneData;

        public LoadActionState(IStateMachine stateMachine, SceneLoader sceneLoader)
        {
            _stateMachine = stateMachine;
            _sceneLoader = sceneLoader;
        }

        public void Enter(SceneData sceneData)
        {
            _sceneData = sceneData;
            _sceneLoader.LoadAsync(_sceneData.ParentScene,OnMainSceneLoaded).Forget();
        }

        public void Exit()
        {
        }

        private void OnMainSceneLoaded()
        {
            _sceneLoader.LoadAsync(_sceneData.SceneName, OnInnerSceneLoaded,true).Forget();
        }

        private void OnInnerSceneLoaded()
        {
            _stateMachine.Enter<ActionLoopState>();
        }
        
        public class Factory : PlaceholderFactory<LoadActionState>
        {
        }
    }
}