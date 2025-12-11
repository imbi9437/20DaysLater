using UnityEngine;

namespace Character.Zombie.States
{
    public class HitState : IState<Zombie>
    {
        private float delay;
        
        public void Enter(Zombie owner)
        {
            owner.Agent.isStopped = true;
            delay = 0f;
            
            if (owner.Hp <= 0) owner.ActiveDieState();
            else owner.SetAnimation(Zombie.IsHit, null);
        }

        public void Update(Zombie owner)
        {
            if (owner.Hp <= 0) return;

            if (delay < 1f)
            {
                delay += Time.deltaTime;
                return;
            }
            
            owner.ChangePrevState();
        }

        public void Exit(Zombie owner)
        {
            owner.Agent.isStopped = false;
        }
    }
}
