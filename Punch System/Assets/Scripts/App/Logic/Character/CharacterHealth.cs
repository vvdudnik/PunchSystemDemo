using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Logic
{
    public class CharacterHealth : MonoBehaviour, IDamageable, ICharacterElement
    {
        public event Action<CharacterBehaviour, float> OnDamage;
        public event Action<CharacterBehaviour, float> OnHeal;
        public event Action<CharacterBehaviour, float> OnRegeneration;

        [SerializeField] private CharacterBehaviour _character;

        public float CurrentHealth = 100;
        public float MaxHealth = 100;
        public bool IsAlive => CurrentHealth > 0;
        public int TeamId => _character.TeamId;
        public bool IsImmortal = false;
        public float CorpseDisappearTime = 5f; // how long corpse is alive
        

        public float RegenerationRate = 0f; // how much health ratio to regenerate (0..1)р
        public float RegenerationTillRatio = 0f; // till what ratio of health regeneration is applied
        public float RegenerationPeriod = 0f; // how often regeneration applied
        public float RegenerationCooldownAfterDamage = 0f;  // how long after damage regeneration is disabled
        private float _regenerationTimer; // how long since last regeneration
        private float _damageCooldownTimer; // how long after damage regeneration is disabled

        void ICharacterElement.Setup(CharacterBehaviour behaviour)
        {
        }

        void ICharacterElement.Simulate(float dt)
        {
            if (!IsAlive || RegenerationRate <= 0f || RegenerationTillRatio <= 0f || RegenerationPeriod <= 0f)
            {
                return;
            }

            if (_damageCooldownTimer > 0f)
            {
                _damageCooldownTimer -= dt;
                return;
            }

            _regenerationTimer += dt;
            if (_regenerationTimer >= RegenerationPeriod)
            {
                _regenerationTimer = 0f;
                
                var maxRegenerationAmount = MaxHealth * RegenerationTillRatio;
                if (CurrentHealth >= maxRegenerationAmount)
                {
                    return;
                }

                var regenerationAmount = RegenerationRate * MaxHealth;
                CurrentHealth = Mathf.Min(CurrentHealth + regenerationAmount, maxRegenerationAmount);
                OnRegeneration?.Invoke(_character, regenerationAmount);
            }
        }

        void ICharacterElement.Deploy()
        {
        }

        void ICharacterElement.Reset()
        {
            OnDamage = null;
            OnHeal = null;
        }

        void ICharacterElement.OnValidate()
        {
            if (_character == null)
            {
                _character = GetComponent<CharacterBehaviour>();
            }
        }

        public void ApplyHitForce(Vector3 force)
        {
            _character.Dynamics.Rigidbody.AddForce(force, ForceMode.Impulse);
        }

        public void ApplyDamage(float damage)
        {
            if (!IsAlive)
            {
                return;
            }
            
            CurrentHealth -= damage;
            _damageCooldownTimer = RegenerationCooldownAfterDamage;
            OnDamage?.Invoke(_character, damage);
            
            if (CurrentHealth <= 0)
            {
                if (IsImmortal)
                {
                    CurrentHealth += damage;
                }
                else
                {
                    CurrentHealth = 0;
                    _character.Die();
            
                    ReleaseAfterDelay(CorpseDisappearTime).Forget();
                }
            }
        }

        
        private async UniTask ReleaseAfterDelay(float delay)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(delay), DelayType.DeltaTime, PlayerLoopTiming.Update, destroyCancellationToken, true);
            if (destroyCancellationToken.IsCancellationRequested)
            {
                return;
            }

            _character.Release();
        }

        public void Heal(float ratio)
        {
            if (!IsAlive)
            {
                return;
            }

            var prevHealth = CurrentHealth;
            CurrentHealth += MaxHealth * ratio;
            if (CurrentHealth > MaxHealth)
            {
                CurrentHealth = MaxHealth;
            }

            OnHeal?.Invoke(_character, CurrentHealth - prevHealth);
        }

        public void SetMaxHealth(int maxHealth)
        {
            var currentRatio = CurrentHealth / MaxHealth;
            MaxHealth = maxHealth;
            CurrentHealth = MaxHealth * currentRatio;
        }
    }
}