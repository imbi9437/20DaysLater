using System;

namespace BehaviourTree
{
    public class ActionNode : Node
    {
        protected Func<INode.NodeState> _onUpdate;

        #region Constructor
        
        public ActionNode(Func<INode.NodeState> onUpdate) => _onUpdate = onUpdate;

        protected ActionNode() { }

        #endregion
    
        public override INode.NodeState Evaluate() => _onUpdate.Invoke();
        public override void Clear() => _onUpdate = null;
    }
}
