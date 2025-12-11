using UnityEngine;

namespace Character.Zombie.States
{
    public class IdleState : IState<Zombie>
    {
        private bool isInit;
        
        public void Enter(Zombie owner)
        {
            owner.ResetHearingParam();

            isInit = false;
        }

        public void Update(Zombie owner)
        {
            owner.GetStateBT(ZombieState.Idle).Evaluate();

            if (isInit || owner.enabled == false) return;

            if (owner.Agent.remainingDistance <= owner.Agent.stoppingDistance)
            {
                isInit = true;
                owner.SetAnimation(Zombie.IsWalk, false);
            }
        }

        public void Exit(Zombie owner)
        {
        
        }
    }
}
