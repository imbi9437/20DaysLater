using UnityEngine;

namespace BehaviourTree
{
    public abstract class Node : INode
    {
        public INode.NodeState LastState { get; protected set; }

        public abstract INode.NodeState Evaluate();
        public abstract void Clear();
    }
}
