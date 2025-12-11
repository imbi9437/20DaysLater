using System;
using System.Collections;
using System.Collections.Generic;
using BehaviourTree;
using Character.Zombie;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Manager;
using Unity.VisualScripting;
using UnityEngine;

public static class ZombieAIMethod
{
    public static INode.NodeState FovCheck(this Zombie zombie)
    {
        Vector3 zombiePos = zombie.transform.position;
        float radius = zombie.viewDistance;
        int playerLayer = zombie.PlayerLayer;
        int exceptMyLayer = ~(1 << zombie.gameObject.layer);

        int count = Physics.OverlapSphereNonAlloc(zombiePos, radius, zombie.ViewColliders, playerLayer);
        if (count <= 0)
        {
            zombie.ViewColliders[0] = null;
            zombie.target = null;
            return INode.NodeState.Fail;
        }
        
        var cols = zombie.ViewColliders;
        
        Vector3 targetPos = cols[0].bounds.center;
        Vector3 targetDir = (targetPos - zombiePos).normalized;
        
        float limit = Mathf.Cos(zombie.viewAngle * Mathf.Deg2Rad);
        float dot = Vector3.Dot(zombie.transform.forward, targetDir);
        
        if (limit > dot) return INode.NodeState.Fail;
        if (Physics.Raycast(zombiePos, targetDir, out RaycastHit hit, radius, exceptMyLayer) == false) return INode.NodeState.Fail;
        
        if (hit.collider != cols[0]) return INode.NodeState.Fail;
        
        
        zombie.target = cols[0].transform;
        return INode.NodeState.Success;
    }

    public static INode.NodeState ChangeState(this Zombie zombie, ZombieState state)
    {
        zombie.ChangeFSMState(state);
        return INode.NodeState.Success;
    }
    
    public static INode.NodeState ResetHearingParam(this Zombie zombie)
    {
        zombie.ResetHearingParam();
        
        return INode.NodeState.Fail;
    }
    
    public static void ActiveDieState(this Zombie zombie)
    {
        zombie.SetAnimation(Zombie.IsDie, true);
        zombie.isActivate = false;
        
        DelayAction(() => zombie.Pool.Release(zombie), 5f).Forget();
    }

    private static async UniTaskVoid DelayAction(Action callback, float delay)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(delay));
        
        callback?.Invoke();
    }
}
