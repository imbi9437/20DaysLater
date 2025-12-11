using UnityEngine;

namespace Character.Zombie.States
{
    public class ChaseState : IState<Zombie>
    {
        public void Enter(Zombie owner)
        {
            
        }

        public void Update(Zombie owner)
        {
            owner.GetStateBT(ZombieState.Chase).Evaluate();
        }

        public void Exit(Zombie owner)
        {
        
        }
    }
}
