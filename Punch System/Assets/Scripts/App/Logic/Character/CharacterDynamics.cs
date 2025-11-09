using System;
using UnityEngine;

namespace App.Logic
{
    public class CharacterDynamics : MonoBehaviour, ICharacterElement

    {
        private CharacterBehaviour _behaviour;

        [Header("Anchor / Spring")]
        public Transform anchor; // точка, вокруг которой "стоит" снеговик (обычно у основания)

        public float positionSpring = 200f; // жесткость возврата по позиции
        public float positionDamper = 25f; // демпфер по позиции
        public float rotationSpring = 40f; // жесткость возврата по вращению
        public float rotationDamper = 5f; // демпфер по вращению
        public float maxTiltAngle = 25f; // ограничение наклона (в градусах)

        [Header("Hit Response")] public float minPunchSpeed = 1.0f; // минимальная скорость руки для удара
        public float impulseMultiplier = 1.5f;

        [Header("Idle Wobble")] public bool enableIdleWobble = true;
        public float wobbleAngle = 10f; // амплитуда покачивания в градусах (X)
        public float wobbleSpeed = 2f; // скорость покачивания (циклов в секунду)
        public Vector3 wobbleAxisLocal = Vector3.forward;

        private float _wobbleTime;
        Vector3 restPosition;
        Quaternion restRotation;
        Vector3 anchorOffset; // смещение центра тела относительно anchor в покое
        Rigidbody _rigidbody;

        public Rigidbody Rigidbody => _rigidbody;


        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();

            if (anchor != null)
            {
                // запоминаем, где находится тело относительно anchor в стартовой позе
                anchorOffset = transform.position - anchor.position;
                restPosition = transform.position;
            }
            else
            {
                anchorOffset = Vector3.zero;
                restPosition = transform.position;
            }

            // целевая ориентация
            restRotation = transform.rotation;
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
            if (_rigidbody == null)
            {
                return;
            }
            //1. Якорение
            Vector3 targetPos = restPosition;

            if (anchor != null)
            {
                targetPos = anchor.position + anchorOffset;
            }

            Vector3 posOffset = transform.position - targetPos;
            Vector3 posVel = _rigidbody.velocity;
            Vector3 posForce = -positionSpring * posOffset - positionDamper * posVel;

            _rigidbody.AddForce(posForce, ForceMode.Acceleration);


            // =========================
            // 2. Вращение: плавное маятниковое качание ±wobbleAngle
            // =========================

            _wobbleTime += deltaTime;
            Quaternion baseRotation = restRotation;

            // целевой угол маятника по синусоиде
            float angle = 0f;

            if (enableIdleWobble)
            {
                //полное колебание туда-обратно
                float omega = Mathf.PI * 2f * wobbleSpeed;
                angle = Mathf.Sin(_wobbleTime * omega) * wobbleAngle;
            }

            // ось наклона в мировых координатах
            Vector3 axisWorld = transform.TransformDirection(wobbleAxisLocal.normalized);

            // целевая ориентация: базовая + наклон вокруг нужной оси
            Quaternion targetRotation = Quaternion.AngleAxis(angle, axisWorld) * baseRotation;

            // вычисляем дельту между текущим и целевым поворотом
            Quaternion current = _rigidbody.rotation;
            Quaternion toTarget = targetRotation * Quaternion.Inverse(current);
            toTarget.ToAngleAxis(out float deltaAngle, out Vector3 deltaAxis);

            if (deltaAngle > 180f)
            {
                deltaAngle -= 360f;
            }

            // защита от "микро-дельт"
            if (Mathf.Abs(deltaAngle) > 0.01f && deltaAxis != Vector3.zero)
            {
                // дополнительное ограничение,  чтобы вообще не выходил за разумные углы
                float clamped = Mathf.Clamp(deltaAngle, -maxTiltAngle, maxTiltAngle);
                float rad = clamped * Mathf.Deg2Rad;
                Vector3 angVel = _rigidbody.angularVelocity;
                Vector3 torque = deltaAxis.normalized * (rad * rotationSpring) - angVel * rotationDamper;

                _rigidbody.AddTorque(torque, ForceMode.Acceleration);
            }
        }

        public void ApplyPunch(Vector3 handVelocity, float handMass, Vector3 hitPoint)
        {
            Debug.LogError("!!! apply punch");
            float speed = handVelocity.magnitude;
            if (speed < minPunchSpeed)
            {
                return;
            }

            Vector3 dir = handVelocity.normalized;
            float impulseMag = speed * handMass * impulseMultiplier;
            Vector3 impulse = dir * impulseMag;

            _rigidbody.AddForceAtPosition(impulse, hitPoint, ForceMode.Impulse);
        }
    }
}