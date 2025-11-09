using UnityEngine;

namespace App.Logic
{
    public interface IDamageable
    {
        public void ApplyDamage(float damage);
        public int TeamId { get; }
    }
}