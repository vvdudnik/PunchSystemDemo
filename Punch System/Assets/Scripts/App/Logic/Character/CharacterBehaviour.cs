using System;
using System.Collections.Generic;
using App.Infrastructure.Extension;
using UnityEngine;

namespace App.Logic
{
    public class CharacterBehaviour : MonoBehaviour
    {
        [SerializeField] private CharacterDynamics _dynamics;
        [SerializeField] private CharacterHealth _health;
        [SerializeField] private CharacterAudio _audio;
        [SerializeField] private CharacterWeaponry _characterWeaponry;
        [SerializeField] private int _teamId;
        [SerializeField] private bool isHero;
        
        private readonly List<ICharacterElement> _elements = new List<ICharacterElement>();

        
        public event Action<CharacterBehaviour> OnDie;
        public event Action<CharacterBehaviour> OnRelease;

        public int TeamId
        {
            get
            {
                return _teamId;
            }
            set
            {
                _teamId = value;
            }
        }

        public CharacterDynamics Dynamics => _dynamics;
        public CharacterHealth Health => _health;
        
        private bool _isValid = false;

        private void Start() //FIX this
        {
            Setup();
        }

        public void Setup()
        {
            if (!isHero)
            {
                _elements.Add(_dynamics);
            }
            
            
            _elements.Add(_health);
            _elements.Add(_characterWeaponry);
            Debug.LogError($"!!! {this.name}");
            foreach (var element in _elements)
            {
                element.Setup(this);
            }

            _isValid = true;
        }
        
        public void Die()
        {
            OnDie?.Invoke(this);
        }

        public void Release()
        {
            OnRelease?.Invoke(this);
        }

        public void Update()
        {
            var dt = Time.deltaTime;

            if (!_isValid || dt.IsApproximatelyEqual(0f))
            {
                return;
            }
            foreach (var element in _elements)
            {
                element.Simulate(dt);
            }
        }

        public void FixedUpdate()
        {
            var dt = Time.fixedDeltaTime;
            if (!_isValid || dt.IsApproximatelyEqual(0f))
            {
                return;
            }

            _dynamics?.SimulateFixed(dt);
        }
        
        public void Reset()
        {
            OnDie = null;
            OnRelease = null;

            foreach (var element in _elements)
            {
                element.Reset();
            }
        }
    }
}