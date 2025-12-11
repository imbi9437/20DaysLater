using UnityEngine;

namespace Character.Player
{
    public class ItemSwapStateMachine : StateMachineBehaviour
    {
        [SerializeField] private bool isOff;
    
        private PlayerItemController _itemController;
        private bool _isComplete;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (_itemController == false) _itemController = animator.GetComponent<PlayerItemController>();
            _isComplete = false;
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (_isComplete) return;
            if (stateInfo.normalizedTime <= 0.5f) return;
        
            if (isOff) _itemController.TakeOffHand();
            else _itemController.TakeOnHand();
        
            _isComplete = true;
        }
    
        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (isOff) return;
        
            if (animator.GetBool(Player.HasNext))
                animator.SetBool(Player.HasNext, false);
        }
    }
}
