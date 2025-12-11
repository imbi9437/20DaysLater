using System.Collections.Generic;
using UnityEngine;

namespace BehaviourTree
{
    public class SequenceNode : Node
    {
        private List<INode> _childNode;
    
        public SequenceNode(List<INode> childNode) => _childNode = childNode;
    
        public override INode.NodeState Evaluate()
        {
            if (_childNode == null || _childNode.Count == 0) return INode.NodeState.Fail;
            
            foreach (var node in _childNode)
            {
                INode.NodeState state = node.Evaluate();
                
                if (state == INode.NodeState.Fail) return INode.NodeState.Fail;
                if (state == INode.NodeState.Running) return INode.NodeState.Running;
            }

            return INode.NodeState.Success;
        }

        public override void Clear()
        {
            foreach (var node in _childNode)
            {
                node.Clear();
            }
            
            _childNode.Clear();
        }
    }
}
