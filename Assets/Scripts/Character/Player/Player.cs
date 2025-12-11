using System;
using Cinemachine;
using Interface;
using Manager;
using ScriptableObjects.Audio;
using UnityEngine;

namespace Character.Player
{
    [RequireComponent(typeof(CharacterController))]
    public partial class Player : Character, IInteractor
    {
        private static readonly int Horizontal = Animator.StringToHash("Horizontal");
        private static readonly int Vertical = Animator.StringToHash("Vertical");
        private static readonly int Speed = Animator.StringToHash("Speed");
        
        private static readonly int IsDie = Animator.StringToHash("Die");
        
        public static readonly int Default = Animator.StringToHash("Default");
        public static readonly int Secondary = Animator.StringToHash("Secondary");
        public static readonly int Reload = Animator.StringToHash("Reload");
        
        public static readonly int TakeOn = Animator.StringToHash("TakeOn");
        public static readonly int TakeOff = Animator.StringToHash("TakeOff");
        public static readonly int HasNext = Animator.StringToHash("HasNext");

        public static Player localPlayer;
        
        private CharacterController _controller;
        
        public IInteractable SelectInteractable { get; set; }
        
        [Header("Player Move")]
        [SerializeField] private CinemachineVirtualCamera virtualCamera;
        [SerializeField] private Transform followTarget;
        [SerializeField] private Aiming aimingTarget;
        
        public float moveSpeed = 5f;

        private float footstepInterval;

        protected override void Awake()
        {
            base.Awake();
            
            localPlayer = this;
            _controller = _collider as CharacterController;
            virtualCamera.Follow = followTarget;
            
            _playerSpeed = moveSpeed;
            
            _animator.SetBool(IsDie, false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnEnable()
        {
            EventBus.OnMove += Move;
            EventBus.OnCrouch += Crouch;
            EventBus.OnSprint += Sprint;

            EventBus.OnInteracting += TryInteract;

            EventBus.OnDie += Die;
            
            Crouch(false);  //처음 시작 시 앉는 상태 벗어나기
        }

        private void OnDisable()
        {
            EventBus.OnMove -= Move;
            EventBus.OnCrouch -= Crouch;
            EventBus.OnSprint -= Sprint;
            
            EventBus.OnInteracting -= TryInteract;

            EventBus.OnDie -= Die;
        }

        private void OnDestroy()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Update()
        {
            RotateAim();
            FindInteractable();
            FootStepSound();
        }

        private void FootStepSound()
        {
            if (footstepInterval <= 0.4f)
            {
                footstepInterval += Time.deltaTime;
                return;
            }

            if (_currentSpeed <= 0) return;
            AudioManager.Instance.Play(SoundType.FootStep, transform.position);
            footstepInterval = 0f;
            SoundPlayManager.CreateSound(_currentSpeed * 3f, transform.position);
        }
        
        
        //Interface 구현 : 피격
        public override void Hit(float damage) => DataManager.Instance.ChangeHp(-damage);

        //사망 이벤트 호출
        private void Die()
        {
            _animator.SetBool(IsDie, true);
            _controller.enabled = false;

            SceneController.LoadScene(SceneType.Ending, 3f);
        }
        public void FindInteractable()
        {
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            
            if (Physics.Raycast(ray, out RaycastHit hit, 15f) == false) return;

            hit.transform.TryGetComponent(out IInteractable interactable);

            if (SelectInteractable == interactable) return;
            
            SelectInteractable?.HoveredExit();
            SelectInteractable = interactable;
            SelectInteractable?.HoveredEnter();
        }

        private void TryInteract(bool isTry)
        {
            if (isTry == false) return;
            if (SelectInteractable == null) return;
            
            SelectInteractable?.Interact(this);
        }
        
    }
}