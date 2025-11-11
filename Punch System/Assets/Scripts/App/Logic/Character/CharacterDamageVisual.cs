using Unity.VisualScripting;
using UnityEngine;

namespace App.Logic
{
    public class CharacterDamageVisual : MonoBehaviour, ICharacterElement
    {
        [SerializeField] private float _healthRatio01 = 0.8f;
        [SerializeField] private float _healthRatio02 = 0.5f;
        [SerializeField] private float _healthRatio03 = 0.2f;
        [SerializeField] private GameObject[] _decalGroup;
        private CharacterHealth _health;

        public void Setup(CharacterBehaviour behaviour)
        {
            _health = behaviour.Health;
            foreach (var decal in _decalGroup)
            {
                decal.SetActive(false);
            }
        }

        public void Deploy()
        {
        }

        public void Simulate(float dt)
        {
        }

        public void Reset()
        {
        }

        public void OnValidate()
        {
        }

        public void ProcessDamageVisual()
        {
            var healthRatio = _health.CurrentHealth / _health.MaxHealth;
            if (healthRatio <= _healthRatio01 && healthRatio > _healthRatio02)
            {
                _decalGroup[0].SetActive(true);
            }
            else if (healthRatio <= _healthRatio02 && healthRatio > _healthRatio03)
            {
                _decalGroup[1].SetActive(true);
            }
            else if(healthRatio <= _healthRatio03)
            {
                _decalGroup[2].SetActive(true);
            }
        }
    }
}