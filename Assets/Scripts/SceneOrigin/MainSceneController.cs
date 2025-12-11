using System;
using System.Collections;
using System.Collections.Generic;
using Generic;
using Manager;
using ScriptableObjects.Audio;
using SoundPlay;
using UnityEngine;

public class MainSceneController : MonoBehaviour
{
    [SerializeField] private float escapeTime;

    [SerializeField] private float reduceHunger;
    [SerializeField] private float reduceThirst;
    [SerializeField] private float reduceHp;

    private ScheduledEvent escapeEvent;
    private ScheduledEvent reduceEvent;
    
    private SoundObject bgmObject;
    private SoundObject rainObject;
    
    private void Start()
    {
        escapeEvent = new ScheduledEvent(EscapeEnd, null, escapeTime);
        reduceEvent = new ScheduledEvent(ChanePlayerParam, null, 1f, true);
        
        Scheduler.RegisterEvent(escapeEvent);
        Scheduler.RegisterEvent(reduceEvent);

        bgmObject = AudioManager.Instance.Play(SoundType.MainBGM, Vector3.zero);
        rainObject = AudioManager.Instance.Play(SoundType.RainBGM, Vector3.zero);
    }

    private void OnDestroy()
    {
        escapeEvent.isEnd = true;
        reduceEvent.isEnd = true;
        
        bgmObject?.Stop();
        rainObject?.Stop();
    }

    private void EscapeEnd(object param)
    {
        //todo : 헬기 소리 출력
        SceneController.LoadScene(SceneType.Ending,1f);
    }

    private void ChanePlayerParam(object param)
    {
        var hunger = DataManager.Instance.GetHunger();
        var thirst = DataManager.Instance.GetThirst();

        DataManager.Instance.ChangeHunger(-reduceHunger);
        DataManager.Instance.ChangeThirst(-reduceThirst);
        
        if (DataManager.Instance.GetHunger() <= 0 || DataManager.Instance.GetThirst() <= 0)
        {
            DataManager.Instance.ChangeHp(-reduceHp);
        }

        if (hunger >= 70f && thirst >= 70f)
        {
            DataManager.Instance.ChangeHp(reduceHp);
        }
    }
}