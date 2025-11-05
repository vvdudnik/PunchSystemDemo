using System;
using UnityEngine;

namespace App.Logic
{
    public class CharacterBehaviour : MonoBehaviour
    {
        [SerializeField] private CharacterDynamics _dynamics;
        [SerializeField] private CharacterHealth _health;
        [SerializeField] private CharacterAudio _audio;
        
        public event Action<CharacterBehaviour> OnDie;
        public event Action<CharacterBehaviour> OnRelease;
        public int TeamId { get; set; }
        
        public CharacterDynamics Dynamics => _dynamics;
        
        public void Die()
        {
            OnDie?.Invoke(this);
        }

        public void Release()
        {
            OnRelease?.Invoke(this);
        }

    }
}