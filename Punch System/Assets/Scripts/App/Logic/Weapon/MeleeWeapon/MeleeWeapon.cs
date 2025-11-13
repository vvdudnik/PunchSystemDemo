using System;
using UnityEngine;

namespace App.Logic
{
    public class MeleeWeapon : Weapon
    {
        [SerializeField] private Collider _weaponCollider;
        [SerializeField] private float _attackCooldownDuration = 3f;
        [SerializeField] private ParticleSystem _hitFx;

        private float _damage = 10f;
        private CharacterBehaviour _owner;
        public override event Action OnAttack;
        public override Type WeaponType => Type.Melee;
        public override CharacterBehaviour Owner => _owner;


        private float _attackCooldownTimer = 0f;
        private bool _isDamageEnabled;
        private Vector3 _lastPosition;
        private Vector3 _velocity;
        private float _mass;


        public override void Setup(CharacterBehaviour behaviour)
        {
            _owner = behaviour;
            _mass = GetComponent<Rigidbody>().mass;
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

        private void OnTriggerEnter(Collider other)
        {
            if (_isDamageEnabled && other.gameObject.layer == LayerMask.NameToLayer("Damageable"))
            {
                var character = other.gameObject.GetComponentInParent<CharacterBehaviour>();
                if (character == null)
                {
                    Debug.LogError(
                        $"melee weapon :: character behaviour not found on object: {other.gameObject.name}");
                    return;
                }
                var isEnemy = character.TeamId != _owner.TeamId;
                if (isEnemy)
                {
                    character.Health.ApplyDamage(_damage);
                    Vector3 hitPoint = other.ClosestPoint(transform.position);
                    character.Dynamics.ApplyPunch(_velocity, _mass, hitPoint);
                    character.DamageVisual.ProcessDamageVisual();
                    ShowFx();
                    OnAttack?.Invoke();
                    _isDamageEnabled = false;
                }
            }
        }
        
        void FixedUpdate()
        {
            _velocity = (transform.position - _lastPosition) / Time.fixedDeltaTime;
            _lastPosition = transform.position;
        }

        private void ShowFx()
        {
            _hitFx.Clear();
            _hitFx.Play();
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