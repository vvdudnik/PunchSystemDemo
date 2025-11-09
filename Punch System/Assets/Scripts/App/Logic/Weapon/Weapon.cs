using System;
using UnityEngine;

namespace App.Logic
{
    public abstract class Weapon : MonoBehaviour
    {
        public enum Type
        {
            Melee,
            Firearm
        }
        public abstract Type WeaponType { get; }
        
        public abstract event Action OnAttack;
        public abstract CharacterBehaviour Owner { get; }
        public abstract void Setup(CharacterBehaviour behaviour);
        public abstract void SetDamage(float damage);
    }
}