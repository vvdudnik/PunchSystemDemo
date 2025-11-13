using System;
using System.Collections.Generic;
using App.Infrastructure.Extension;
using App.Infrastructure.Objects;
using App.Logic.UI.HUD;
using UnityEngine;
using UnityEngine.Serialization;

namespace App.Logic
{
    public class CharacterBehaviour : ObjectBehaviour
    {
        [SerializeField] private CharacterDynamics _dynamics;
        [SerializeField] private CharacterHealth _health;
        [SerializeField] private CharacterAudio _audio;
        [SerializeField] private CharacterDamageVisual _characterDamageVisual;
        [SerializeField] private CharacterWeaponry _characterWeaponry;
        [SerializeField] private HudCharacterWidget _hudHealthWidget;
        [SerializeField] private HudDamageBehaviour _hudDamageBehaviour;
        [SerializeField] private int _teamId;
        [SerializeField] private bool _isHero;

        private readonly List<ICharacterElement> _elements = new List<ICharacterElement>();

        public event Action<CharacterBehaviour> OnDie;
        public event Action<CharacterBehaviour> OnRelease;

        public bool IsHero => _isHero;

        public int TeamId
        {
            get { return _teamId; }
            set { _teamId = value; }
        }

        public CharacterDynamics Dynamics => _dynamics;
        public CharacterHealth Health => _health;
        public CharacterDamageVisual DamageVisual => _characterDamageVisual;
        public CharacterWeaponry CharacterWeaponry => _characterWeaponry;
        
        

        private bool _isValid = false;

        public void Setup()
        {
            if (!_isHero)
            {
                _elements.Add(_dynamics);
                _elements.Add(_characterDamageVisual);

                if (_hudHealthWidget != null)
                {
                    _hudHealthWidget.Setup(this);
                }

                if (_hudDamageBehaviour != null)
                {
                    _hudDamageBehaviour.Setup(this);
                }
            }

            _elements.Add(_health);
            _elements.Add(_characterWeaponry);
            _elements.Add(_audio);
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
        
        public void Deploy()
        {
            foreach (var element in _elements)
            {
                element.Deploy();
            }
        }


    }
}