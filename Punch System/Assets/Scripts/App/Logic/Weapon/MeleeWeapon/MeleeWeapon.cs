using System;
using UnityEngine;

namespace App.Logic
{
    public class MeleeWeapon : Weapon
    {
        [SerializeField] private Collider _weaponCollider;
        [SerializeField] private float _attackCooldownDuration = 3f;

        private float _damage = 10f;
        private CharacterBehaviour _owner;
        public override event Action OnAttack;
        public override Type WeaponType => Type.Melee;
        public override CharacterBehaviour Owner => _owner;


        private float _attackCooldownTimer = 0f;
        private bool _isDamageEnabled;


        public override void Setup(CharacterBehaviour behaviour)
        {
            _owner = behaviour;
        }


        public override void SetDamage(float damage)
        {
            _damage = damage;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            _attackCooldownTimer -= dt;
            if (_attackCooldownTimer <= 0f)
            {
                _attackCooldownTimer = _attackCooldownDuration;
                _isDamageEnabled = true;
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_isDamageEnabled && collision.gameObject.layer == LayerMask.NameToLayer("Character"))
            {
                var character = collision.gameObject.GetComponentInChildren<CharacterBehaviour>();
                if (character == null)
                {
                    Debug.LogError(
                        $"melee weapon :: character behaviour not found on object: {collision.gameObject.name}");
                    return;
                }
                var isEnemy = character.TeamId != _owner.TeamId;
                if (isEnemy)
                {
                    character.Health.ApplyDamage(_damage);
                    OnAttack?.Invoke();
                    _isDamageEnabled = false;
                }
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_weaponCollider == null)
            {
                _weaponCollider = GetComponent<Collider>();
            }
        }
#endif
    }
}