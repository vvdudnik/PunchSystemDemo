using UnityEngine;

namespace App.Logic
{
    public class CharacterWeaponry : MonoBehaviour, ICharacterElement
    {
        [SerializeField] private Weapon[] _weaponSlots;
        [SerializeField] private float _damage = 10f;
        
        public void Setup(CharacterBehaviour behaviour)
        {
            if (_weaponSlots != null)
            {
                foreach (var slot in _weaponSlots)
                {
                    slot.Setup(behaviour);
                    slot.SetDamage(_damage);
                }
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
    }
}