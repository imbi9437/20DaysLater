using System;
using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTree
{
    public class SelectorNode : INode
    {
        private List<INode> _childNode;
        
        public SelectorNode(List<INode> childNode) => _childNode = childNode;
        
        public INode.NodeState Evaluate()
        {
            if (_childNode == null || _childNode.Count == 0) return INode.NodeState.Fail;

            foreach (var node in _childNode)
            {
                INode.NodeState state = node.Evaluate();
                
                if (state == INode.NodeState.Fail) continue;
                
                return state;
            }
            
            return INode.NodeState.Fail;
        }

        public void Clear()
        {
            foreach (var node in _childNode)
            {
                node.Clear();
            }
            
            _childNode.Clear();
        }
    }
}
