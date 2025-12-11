using BehaviourTree;
using Interface;
using Manager;
using ScriptableObjects.Audio;
using UnityEngine;

namespace Character.Zombie.BT
{
    public class AttackNode : ActionNode
    {
        private readonly Zombie _zombie;

        public AttackNode(Zombie zombie)
        {
            _zombie = zombie;

            _onUpdate = Attack;
        }

        private INode.NodeState Attack()
        {
            //todo : 좀비 공격 사운드, 이동 정지
            
            if (_zombie.target.TryGetComponent(out IHitable hitable) == false) return INode.NodeState.Fail;
            
            AudioManager.Instance.Play(SoundType.ZombieBite, _zombie.transform.position);
            _zombie.SetAnimation(Zombie.IsAttack, null);
            hitable.Hit(_zombie.Damage);
            return INode.NodeState.Success;
        }
    }
}
