using UnityEngine;

namespace Manager
{
    public partial class DataManager
    {
        public float GetHp() => _userData.playerData.hp;
        public float GetStamina() => _userData.playerData.stamina;
        public float GetHunger() => _userData.playerData.hunger;
        public float GetThirst() => _userData.playerData.thirst;


        private void InitUserData()
        {
            _userData = new UserData();

            _userData.playerData.hp = PlayerData.MaxHp;
            _userData.playerData.stamina = PlayerData.MaxStamina;
            _userData.playerData.hunger = PlayerData.MaxHunger;
            _userData.playerData.thirst = PlayerData.MaxThirst;
        }
        
        public void ChangeHp(float value)
        {
            float hp = GetHp();
            
            if (hp <= 0) return;
            if (hp >= PlayerData.MaxHp && value >= 0) return;
            
            float next = hp + value;
            _userData.playerData.hp = Mathf.Min(next, PlayerData.MaxHp);
            
            EventBus.Instance.OnChangeHp?.Invoke(new ChangeValue<float>(hp, next));

            if (_userData.playerData.hp <= 0)
            {
                EventBus.Instance.OnDie?.Invoke();
            }
        }

        public void ChangeStamina(float value)
        {
            float stamina = GetStamina();
            
            if (stamina > PlayerData.MaxStamina && value >= 0) return;
            if (stamina < 0 && value <= 0) return;
            
            float next = stamina + value;
            _userData.playerData.stamina = Mathf.Min(next, PlayerData.MaxStamina);
            EventBus.Instance.OnChangeStamina?.Invoke(new ChangeValue<float>(stamina, next));
        }
        
        public void ChangeHunger(float value)
        {
            float hunger = GetHunger();
            
            if (hunger > PlayerData.MaxHunger && value >= 0) return;
            if (hunger < 0 && value <= 0) return;
            
            float next = hunger + value;
            _userData.playerData.hunger = Mathf.Min(next, PlayerData.MaxHunger);
            EventBus.Instance.OnChangeHunger?.Invoke(new ChangeValue<float>(hunger, next));
        }

        public void ChangeThirst(float value)
        {
            float thirst = GetThirst();
            
            if (thirst > PlayerData.MaxThirst && value >= 0) return;
            if (thirst < 0 && value <= 0) return;
            
            float next = thirst + value;
            _userData.playerData.thirst = Mathf.Min(next, PlayerData.MaxThirst);
            EventBus.Instance.OnChangeThirst?.Invoke(new ChangeValue<float>(thirst, next));
        }
    }
}
