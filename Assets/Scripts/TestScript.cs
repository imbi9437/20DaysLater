using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Extensions;
using Interface;
using Item.Instance;
using Manager;
using ScriptableObjects.Item;
using UnityEngine;
using UnityEngine.EventSystems;



public class TestScript : MonoBehaviour
{
    public ItemData[] itemData;
    public int count;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            for (int i = 0; i < itemData.Length; i++)
            {
                var instance = DataManager.Instance.CreateItem(itemData[i], count);
            
                DataManager.Instance.AddItem(instance, out _, out _);
            }
            
        }
    }
}