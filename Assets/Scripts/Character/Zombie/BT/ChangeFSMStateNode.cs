using System;
using BehaviourTree;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class ChangeFsmStateNode<T> : ActionNode
    {
        private readonly StateMachine<T> _machine;
        private readonly IState<T> _targetState;
        
        public ChangeFsmStateNode(StateMachine<T> machine, IState<T> targetState)
        {
            _machine = machine;
            _targetState = targetState;
            
            _onUpdate = ChangeState;
        }

        private INode.NodeState ChangeState()
        {
            _machine.ChangeState(_targetState);
            return INode.NodeState.Success;
        }
    }
}
