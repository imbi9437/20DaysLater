using BehaviourTree;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class MovePosUsingNav : ActionNode
    {
        private Zombie _zombie;

        public MovePosUsingNav(Zombie target)
        {
            _zombie = target;
            
            _onUpdate = Move;
        }
        
        private INode.NodeState Move()
        {
            _zombie.Agent.isStopped = false;
            _zombie.SetAnimation(Zombie.IsWalk, true);
            
            _zombie.Agent.SetDestination(_zombie.TargetPos);
            
            if (_zombie.Agent.remainingDistance <= _zombie.Agent.stoppingDistance)
            {
                _zombie.Agent.isStopped = true;
                _zombie.SetAnimation(Zombie.IsWalk, false);
                return INode.NodeState.Success;
            }
            
            return INode.NodeState.Running;
        }
    }
}
