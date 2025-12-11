using System;
using System.Collections.Generic;
using BehaviourTree;
using Character.Zombie.States;
using Manager;
using ScriptableObjects.Audio;
using SoundPlay;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

namespace Character.Zombie
{
    public enum ZombieState
    {
        Idle,
        Chase,
        Hit,
    }

    [RequireComponent(typeof(NavMeshAgent))]
    public class Zombie : Character, ICanHearing
    {
        public static readonly int IsWalk = Animator.StringToHash("IsWalk");
        public static readonly int IsAttack = Animator.StringToHash("Attack");
        public static readonly int IsHit = Animator.StringToHash("Hit");
        public static readonly int IsDie = Animator.StringToHash("IsDie");
        
        public const float FOVDelay = 0.2f;
        public const float FovMissingDelay = 4f;
        
        private NavMeshAgent _agent;
        
        private Dictionary<ZombieState, AIStructure<Zombie>> behaviourDic;
        private StateMachine<Zombie> fsm;
        
        public float viewAngle;
        public float viewDistance;

        [SerializeField] private float attackRange;
        [SerializeField] private float attackDelay;
        [SerializeField] private float damage;
        
        [SerializeField] private ParticleSystem hitParticle;

        private int playerLayer;

        [SerializeField] private Collider[] viewColliders;
        
        private bool isHeardSound;
        
        public Transform target;
        
        private Vector3 targetPos;
        
        public NavMeshAgent Agent => _agent;
        public Collider[] ViewColliders => viewColliders;
        
        public Vector3 Position => transform.position;
        public Vector3 TargetPos => targetPos;
        public bool IsHeardSound => isHeardSound;
    
        public int PlayerLayer => playerLayer;
        
        public float AttackRange => attackRange;
        public float AttackDelay => attackDelay;
        public float Damage => damage;

        private ObjectPool<Zombie> pool;
        
        public ObjectPool<Zombie> Pool => pool;

        public bool isActivate;

        private float howlingTime;
        private float curHowlingTime;
        
        protected override void Awake()
        {
            base.Awake();
            _agent = GetComponent<NavMeshAgent>();
            
            _hp = 100;
            playerLayer = 1 << LayerMask.NameToLayer("Player");
            viewColliders = new Collider[1];
            isActivate = true;
            InitializeAI();
        }

        private void Update()
        {
            if (isActivate == false) return;
            fsm.Update();
            
            curHowlingTime += Time.deltaTime;
            
            if (target != null) targetPos = target.position;
        }

        private void OnEnable()
        {
            SoundPlayManager.RegisterHearing(this);
            ChangeFSMState(ZombieState.Idle);
            isHeardSound = false;
            target = null;
            _hp = 100f;
            isActivate = true;
        }

        private void OnDisable()
        {
            SoundPlayManager.UnregisterHearing(this);
        }

        public void SetAnimation(int animIndex, object value)
        {
            switch (value)
            {
                case bool b:
                    _animator.SetBool(animIndex, b);
                    break;
                case float f:
                    _animator.SetFloat(animIndex, f);
                    break;
                case int i:
                    _animator.SetInteger(animIndex, i);
                    break;
                default:
                    _animator.SetTrigger(animIndex);
                    break;
            }
        }

        public void InitPool(ObjectPool<Zombie> controller)
        {
            pool = controller;
        }
        
        public void Hearing(Vector3 soundPos)
        {
            if (isHeardSound) return;
            isHeardSound = true;
            
            targetPos = soundPos;
        }

        public void ResetHearingParam() => isHeardSound = false;
    
    
    
    
    
    
    
    
        private void InitializeAI()
        {
            fsm = new StateMachine<Zombie>(this);
            behaviourDic = new Dictionary<ZombieState, AIStructure<Zombie>>();

            var idleNode = ZombieAIFactory.CreateNormalIdleStateBT(this);
            var chaseNode = ZombieAIFactory.CreateNormalChaseStateBT(this);
        
            var hitSt = new AIStructure<Zombie>(null, new HitState());
            var idleSt = new AIStructure<Zombie>(idleNode, new IdleState());
            var chaseSt = new AIStructure<Zombie>(chaseNode, new ChaseState());

            behaviourDic.TryAdd(ZombieState.Idle, idleSt);
            behaviourDic.TryAdd(ZombieState.Chase, chaseSt);
            behaviourDic.TryAdd(ZombieState.Hit, hitSt);
        }

        public INode GetStateBT(ZombieState state) => behaviourDic[state].btRoot;
        public void ChangeFSMState(ZombieState state) => fsm.ChangeState(behaviourDic[state].state);
        public void ChangePrevState() => fsm.RollBackState();
    
        public override void Hit(float hitDamage)
        {
            _hp -= hitDamage;
            hitParticle.Play();
            AudioManager.Instance.Play(SoundType.ZombieHit, transform.position);
        }

        #if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            var rotate = Quaternion.Euler(0, -viewAngle * 0.5f, 0);
            
            UnityEditor.Handles.color = Color.green;
            UnityEditor.Handles.DrawWireDisc(transform.position, Vector3.up, viewDistance);
            UnityEditor.Handles.color = new Color(1,0,0,0.5f);
            UnityEditor.Handles.DrawSolidArc(transform.position, Vector3.up, rotate * transform.forward, viewAngle, viewDistance);
            
            if (viewColliders.Length <= 0) return;
            if (viewColliders[0] == null) return;
            
            var targetPos = viewColliders[0].bounds.center;
            var targetDir = (targetPos - transform.position).normalized;
            
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(transform.position, transform.position + targetDir * viewDistance);
        }
        #endif
    }
}