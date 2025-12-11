using System;
using Character.Player;
using Item.Instance;
using Manager;
using ScriptableObjects.Audio;
using ScriptableObjects.Item;
using UnityEngine;

namespace Item.Object
{
    public class ConsumeObject : ItemObject
    {
        private ConsumeInstance consumeInstance;
        private ConsumeData consumeData;

        public override void Init(ItemInstance itemInstance, bool isWorld = false)
        {
            base.Init(itemInstance, isWorld);
            consumeInstance = itemInstance as ConsumeInstance;
            itemInstance.TryGetData(out consumeData);
        }

        public override void PrimaryAction(PlayerItemController player)
        {
            if (consumeInstance == null) return;
            if (consumeInstance.CanUse() == false) return;
            consumeInstance.ResetCoolDown();
            
            var type = consumeData.consumeType;
            var soundType = SoundType.Drink;

            switch (type)
            {
                case ConsumeType.Stamina:
                    DataManager.Instance.ChangeStamina(consumeData.consumeValue);
                    break;
                case ConsumeType.Hunger:
                    soundType = SoundType.Eat;
                    DataManager.Instance.ChangeHunger(consumeData.consumeValue);
                    break;
                case ConsumeType.Thirst:
                    soundType = SoundType.Drink;
                    DataManager.Instance.ChangeThirst(consumeData.consumeValue);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            AudioManager.Instance.Play(soundType, transform.position);
            player.SetAnimationClip(0, consumeData.useAnimations[0]);
            player.SetAnimation(Character.Player.Player.Default, null);
            
            
            //todo : 애니메이션 끝나고 실행
            consumeInstance.count--;
            EventBus.Instance.OnChangeCurItemInfo?.Invoke(consumeInstance);
            if (consumeInstance.count <= 0) DataManager.Instance.RemoveItem(consumeInstance);
        }
    }
}
