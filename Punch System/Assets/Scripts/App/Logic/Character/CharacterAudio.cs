using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace App.Logic
{
    public class CharacterAudio : MonoBehaviour, ICharacterElement
    {
        private CharacterBehaviour _character;
        [Header("Audio Sources")]
        [SerializeField] private AudioSource _attackAudioSource;
        [SerializeField] private AudioSource _deathAudioSource;


        [Header("Audio Clips")]
        [SerializeField] private AudioClip _attackClip;
        [SerializeField] private AudioClip _deathClip;
        public void Setup(CharacterBehaviour behaviour)
        {
            _character = behaviour;
        }

        public void Deploy()
        {
            _character.OnDie += OnDiedSound;
            var weapons = _character.CharacterWeaponry.Weapons;
            foreach (var weapon in weapons)
            {
                if (weapon != null)
                {
                    weapon.OnAttack += OnAttackSound;
                }
            }
        }

        public void Simulate(float dt)
        {
        }

        public void Reset()
        {
            _character.OnDie -= OnDiedSound;
            var weapons = _character.CharacterWeaponry.Weapons;

            foreach (var weapon in weapons)
            {
                if (weapon != null)
                {
                    weapon.OnAttack -= OnAttackSound;
                }
            }
        }

        private void OnAttackSound()
        {
            if (_attackAudioSource != null && _attackClip != null)
            {
                _attackAudioSource.PlayOneShot(_attackClip);
            }
        }

        private void OnDiedSound(CharacterBehaviour behaviour)
        {
            if (_deathAudioSource != null && _deathClip != null)
            {
                _deathAudioSource.PlayOneShot(_deathClip);
            }
        }

        public void OnValidate()
        {
        }
    }
}