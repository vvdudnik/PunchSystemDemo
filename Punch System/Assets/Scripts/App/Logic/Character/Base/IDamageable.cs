using UnityEngine;

namespace App.Logic
{
    public interface IDamageable
    {
        public void ApplyHitForce(Vector3 force);
        public void ApplyDamage(float damage);
        public int TeamId { get; }
    }
}