using System;
using System.Collections.Generic;
using BehaviourTree;
using Character.Zombie.BT;

namespace Character.Zombie
{
    public static class ZombieAIFactory
    {
    
        public static INode CreateNormalIdleStateBT(Zombie zombie)
        {
            //if hit
            var changeToHit = new ActionNode(() => zombie.ChangeState(ZombieState.Hit));
            var checkHit = new CheckHitNode(zombie, changeToHit);
        
            //fov Check
            var findFov = new ActionNode(zombie.FovCheck);
            var fovDelay = new CheckDelayNode(Zombie.FOVDelay, findFov);
            var changeToChase = new ActionNode(() => zombie.ChangeState(ZombieState.Chase));
            var fovSequence = new SequenceNode(new List<INode> {fovDelay, changeToChase});
        
            //Sound Check
            var moveSoundPos = new MovePosUsingNav(zombie);
            var checkSound = new CheckHearingNode(zombie, moveSoundPos);
            var resetHearing = new ActionNode(zombie.ResetHearingParam);
            var soundSequence = new SequenceNode(new List<INode> {checkSound, moveSoundPos, resetHearing});
        
            var rootNode = new SelectorNode(new List<INode> {checkHit, fovSequence, soundSequence});
            return rootNode;
        }

        public static INode CreateNormalChaseStateBT(Zombie zombie)
        {
            // if hit
            var changeToHit = new ActionNode(() => zombie.ChangeState(ZombieState.Hit));
            var checkHit = new CheckHitNode(zombie, changeToHit);
            
            //missing player
            var findFov = new ActionNode(zombie.FovCheck);
            var fovDelay = new CheckDelayNode(Zombie.FOVDelay, findFov);
            var changeToIdle = new ActionNode(() => zombie.ChangeState(ZombieState.Idle));
            var isMissing = new MissingTargetNode(zombie, Zombie.FovMissingDelay, changeToIdle);
            
            //check attackable
            var attack = new AttackNode(zombie);
            var checkAttack = new CheckDistanceNode(zombie, attack);
            
            //chase player
            var chase = new MovePosUsingNav(zombie);
            
            var rootNode = new SelectorNode(new List<INode> {checkHit, fovDelay, isMissing, checkAttack, chase});
            return rootNode;
        }
    }
}
