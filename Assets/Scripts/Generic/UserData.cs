using System;
using System.Collections;
using System.Collections.Generic;
using Item;
using UnityEngine;

[Serializable]
public class UserData
{
    public string userName;
    
    public PlayerData playerData = new PlayerData();
}


[Serializable]
public class PlayerData
{
    public const float MaxHp = 100f;
    public const float MaxStamina = 100f;
    public const float MaxHunger = 100f;
    public const float MaxThirst = 100f;
    
    public float hp = 100f;
    public float stamina;
    public float hunger;
    public float thirst;

    public Inventory inventory = new Inventory();
}