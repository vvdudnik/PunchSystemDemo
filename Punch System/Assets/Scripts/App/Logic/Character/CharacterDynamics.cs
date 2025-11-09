using System;
using UnityEngine;

namespace App.Logic
{
    public class CharacterDynamics : MonoBehaviour, ICharacterElement

    {
        private CharacterBehaviour _behaviour;

        
        public float minImpactVelocity = 0.7f;    // минимальная скорость руки для учета удара
        public float forceMultiplier = 1.5f;      // настрой чувствительность
        public float torqueMultiplier = 0.5f;     // сколько момента крутить от удара
        
        public float wobbleAmplitude = 2.5f;      // амплитуда покачивания (в градусах)
        public float wobbleSpeed = 0.8f;          // скорость колебания (Гц)
        public float wobbleSmoothness = 2f;       // сглаживание (чем выше, тем мягче)
        public float maxWobbleTorque = 2f;        // ограничение силы кручения
        public Vector3 wobbleAxis = Vector3.right; // ось покачивания (можно Vector3.forward или Vector3.right)
        private Rigidbody _rigidbody;
        
        private float timeOffset;
        private Vector3 targetTorque;

        public Rigidbody Rigidbody => _rigidbody;
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.layer != LayerMask.NameToLayer("Character"))
            {
                return;
            }

            var relativeVelocity = collision.relativeVelocity;
            float impactSpeed = relativeVelocity.magnitude;

            if (impactSpeed < minImpactVelocity) return;

            // "Масса" руки/объекта
            float otherMass = collision.rigidbody ? collision.rigidbody.mass : 1f;

            // Импульс
            float impulse = impactSpeed * otherMass * forceMultiplier;

            // Точка удара
            ContactPoint contact = collision.GetContact(0);
            Vector3 dir = relativeVelocity.normalized;

            // Добавим силу в точку удара — joint сам превратит это в раскачивание
            _rigidbody.AddForceAtPosition(dir * impulse, contact.point, ForceMode.Impulse);

            // Небольшой дополнительный крутящий момент, чтобы было живее
            Vector3 torqueAxis = Vector3.Cross(Vector3.up, dir);
            _rigidbody.AddTorque(torqueAxis * impulse * torqueMultiplier, ForceMode.Impulse);
        }
        
        void ICharacterElement.Setup(CharacterBehaviour behaviour)
        {
            _behaviour = behaviour;
        }

        private void OnCharacterDie(CharacterBehaviour behaviour)
        {
            //
        }

        void ICharacterElement.Simulate(float dt)
        {
        }
        
        void ICharacterElement.Deploy()
        {
            _behaviour.OnDie += OnCharacterDie;
        }

        void ICharacterElement.Reset()
        {
           
        }

        void ICharacterElement.OnValidate()
        {
            
        }



        public void SimulateFixed(float deltaTime)
        {
            float angle = Mathf.Sin((Time.time + timeOffset) * wobbleSpeed) * wobbleAmplitude;
            
            float wobbleStrength = 40f; // покрути это значение в инспекторе

            Vector3 torque = wobbleAxis.normalized * (angle * Mathf.Deg2Rad * wobbleStrength);
            // переводим в вектор силы (мелкое вращение)
            // Vector3 torque = wobbleAxis.normalized * angle * 0.01f * _rigidbody.mass;
            //
            // Плавное сглаживание, чтобы не дёргалось
            targetTorque = Vector3.Lerp(targetTorque, torque, Time.fixedDeltaTime * wobbleSmoothness);

            // Ограничиваем, чтобы не переворачивался
            if (targetTorque.magnitude > maxWobbleTorque)
                targetTorque = targetTorque.normalized * maxWobbleTorque;

            // Применяем момент кручения
            _rigidbody.AddTorque(targetTorque, ForceMode.Acceleration);

        }

        
    }
}