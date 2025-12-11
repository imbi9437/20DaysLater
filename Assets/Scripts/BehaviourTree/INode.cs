namespace BehaviourTree
{
    public interface INode
    {
        public enum NodeState
        {
            Running = 1,
            Success = 2,
            Fail = 3,
        }

        public NodeState Evaluate();
        public void Clear();
    }
}






