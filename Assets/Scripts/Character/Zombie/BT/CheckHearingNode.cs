using System;
using BehaviourTree;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class CheckHearingNode : DecoratorNode
    {
        private readonly Zombie _zombie;
        
        public CheckHearingNode(Zombie zombie,INode child) : base(child)
        {
            _zombie = zombie;
            
            _child = child;
            _condition = IsHearing;
        }

        private bool IsHearing()
        {
            return _zombie.IsHeardSound;
        }
    }
}
