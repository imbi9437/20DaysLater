using System;
using BehaviourTree;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class MissingTargetNode : DecoratorNode
    {
        private readonly Zombie _zombie;

        private float _targetDelay;
        private float _curDelay;

        public MissingTargetNode(Zombie zombie, float delay, INode child) : base(child)
        {
            _child = child;
            _zombie = zombie;

            _targetDelay = delay;
            _curDelay = 0;
            
            _condition = CheckDelay;
        }

        private bool CheckDelay()
        {
            if (_zombie.target != null)
            {
                _curDelay = 0;
                return false;
            }

            _curDelay = _curDelay >= _targetDelay ? 0 : _curDelay + Time.deltaTime;
            return _curDelay >= _targetDelay;
        }
    }
}
