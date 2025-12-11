using System;
using BehaviourTree;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class CheckDelayNode : DecoratorNode
    {
        private readonly float _targetTime;
        private float _curTime;
        
        public CheckDelayNode(float delay,INode child) : base(child)
        {
            _child = child;
            _targetTime = delay;
            _curTime = 0;
            
            _condition = CheckDelay;
        }

        private bool CheckDelay()
        {
            bool isOver = _curTime >= _targetTime;
            
            if (isOver) _curTime = 0;
            else _curTime += Time.deltaTime;
            
            return isOver;
        }
    }
}
