using System;
using BehaviourTree;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class CheckDistanceNode : DecoratorNode
    {
        private Zombie _zombie;
        
        private float _requireDistance;
        private float _requireDelay;
        
        private float _curDelay;

        public CheckDistanceNode(Zombie zombie, INode child) : base(child)
        {
            _child = child;

            _zombie = zombie;
            _requireDistance = _zombie.AttackRange;
            _requireDelay = _zombie.AttackDelay;
            
            _condition = CheckAttackable;
        }

        private bool CheckAttackable()
        {
            if (_zombie.target == null) return false;
            
            _curDelay += Time.deltaTime;
            
            bool checkDistance = Vector3.Distance(_zombie.Position, _zombie.target.position) <= _requireDistance;
            bool checkDelay = _curDelay >= _requireDelay;
            
            if (checkDelay) _curDelay = 0;
            
            return checkDistance && checkDelay;
        }
    }
}
