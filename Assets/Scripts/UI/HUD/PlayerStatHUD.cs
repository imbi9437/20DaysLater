using System;
using Manager;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    public class PlayerStatHUD : MonoBehaviour
    {
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Image hunger;
        [SerializeField] private Image thirst;
        [SerializeField] private Image stamina;
        
        private void OnEnable()
        {
            Init();
            
            EventBus.Instance.OnChangeHp += ChangeHp;
            EventBus.Instance.OnChangeThirst += ChangeThirst;
            EventBus.Instance.OnChangeHunger += ChangeHunger;
            EventBus.Instance.OnChangeStamina += ChangeStamina;
        }

        private void OnDisable()
        {
            EventBus.Instance.OnChangeHp -= ChangeHp;
            EventBus.Instance.OnChangeThirst -= ChangeThirst;
            EventBus.Instance.OnChangeHunger -= ChangeHunger;
            EventBus.Instance.OnChangeStamina -= ChangeStamina;
        }

        private void Init()
        {
            hpSlider.value = Mathf.InverseLerp(0, PlayerData.MaxHp, DataManager.Instance.GetHp());
            hunger.fillAmount = Mathf.InverseLerp(0, PlayerData.MaxHunger, DataManager.Instance.GetHunger());
            thirst.fillAmount = Mathf.InverseLerp(0, PlayerData.MaxThirst, DataManager.Instance.GetThirst());
            stamina.fillAmount = Mathf.InverseLerp(0, PlayerData.MaxStamina, DataManager.Instance.GetStamina());
        }
        
        private void ChangeHp(ChangeValue<float> value)
        {
            hpSlider.value = Mathf.InverseLerp(0, PlayerData.MaxHp, value.current);
        }

        private void ChangeThirst(ChangeValue<float> value)
        {
            thirst.fillAmount = Mathf.InverseLerp(0, PlayerData.MaxThirst, value.current);
        }
        
        private void ChangeHunger(ChangeValue<float> value)
        {
            hunger.fillAmount = Mathf.InverseLerp(0, PlayerData.MaxHunger, value.current);
        }
        
        private void ChangeStamina(ChangeValue<float> value)
        {
            stamina.fillAmount = Mathf.InverseLerp(0, PlayerData.MaxStamina, value.current);
        }
    }
}
