using System;
using BehaviourTree;
using Interface;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class CheckHitNode : DecoratorNode
    {
        private float maxHp;
        private IHitable target;
        public float lastHp;

        public CheckHitNode(IHitable target,INode child) : base(child)
        {
            _child = child;
            _condition = CheckHit;
            
            this.target = target;
            maxHp = target.Hp;
            lastHp = target.Hp;
        }

        private bool CheckHit()
        {
            bool isHit = target.Hp < lastHp;
            
            if (isHit) lastHp = target.Hp;
            if (lastHp <= 0) lastHp = maxHp;
            return isHit;
        }
    }
}
