using System;
using UnityEngine;

namespace App.Logic
{
    [Serializable]
    public class ObjectDynamics 
    {
        private readonly Rigidbody _rigidbody;
        public Rigidbody Rigidbody => _rigidbody;
        public Quaternion Rotation => _rigidbody.transform.rotation;
        public Vector3 Position => _rigidbody.transform.position;
        public ObjectDynamics(Rigidbody rigidbody)
        {   
            _rigidbody = rigidbody;
        }

        public virtual void SimulateFixed(float deltaTime)
        {
            
        }
    }
}