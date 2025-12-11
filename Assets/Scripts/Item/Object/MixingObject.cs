using Interface;
using Manager;
using UnityEngine;

namespace Item.Object
{
    [RequireComponent(typeof(Collider))]
    public class MixingObject : MonoBehaviour, IInteractable
    {
        public void HoveredEnter()
        {
            GlobalUIManager.Instance.Show(GlobalUIType.MixingPopup, null, null);
        }

        public void HoveredExit()
        {
            GlobalUIManager.Instance.Hide(GlobalUIType.MixingPopup);
        }

        public void Interact(IInteractor interactor)
        {
            
        }
    }
}
