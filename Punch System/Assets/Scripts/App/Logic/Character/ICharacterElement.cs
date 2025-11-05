namespace App.Logic
{
    public interface ICharacterElement
    {
        void Setup(CharacterBehaviour behaviour);
        void Deploy();
        void Simulate(float dt);
        void Reset();
        void OnValidate();
    }
}