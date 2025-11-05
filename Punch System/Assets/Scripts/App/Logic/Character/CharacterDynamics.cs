using System;
using UnityEngine;

namespace App.Logic
{
    public class CharacterDynamics : ObjectDynamics, ICharacterElement

    {
        private CharacterBehaviour _behaviour;
        private int _collisionCounter;
        public bool IsTouchingCollider => _collisionCounter > 0;
        

        public CharacterDynamics(Rigidbody rigidbody) : base(rigidbody)
        {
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

        public override void SimulateFixed(float deltaTime)
        {
            base.SimulateFixed(deltaTime);

            //TO DO Dynamic action


        }

        
    }
}