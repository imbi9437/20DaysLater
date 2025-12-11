using System;
using UnityEngine;

namespace BehaviourTree
{
    public class DecoratorNode : Node
    {
        protected INode _child;
        protected Func<bool> _condition;

        #region Constructor
        
        public DecoratorNode(INode child, Func<bool> condition)
        {
            _child = child;
            _condition = condition;
        }

        protected DecoratorNode(INode child)
        {
            _child = child;
        }

        #endregion
        
        public override INode.NodeState Evaluate()
        {
            if (_condition == null || _child == null) return INode.NodeState.Fail;
            if (_condition?.Invoke() == false) return INode.NodeState.Fail;
            
            return _child.Evaluate();
        }

        public override void Clear()
        {
            _child = null;
            _condition = null;
        }
    }
}
