using System;
using UnityEngine;

namespace Manager
{
    public class InputManager : MonoSingleton<InputManager>
    {
        private Vector2 inputValue;
        private bool isSprint;
        private bool isCrouch;

        private bool isCancel;
        private bool isEnter;
        private bool isTap;
        private bool isPrev;
        private bool isNext;

        private bool isToggledTab;
        private bool isInteracting;

        private bool isPrimary;
        private bool isSecondary;
        
        private void Update()
        {
            CheckMoveInput();
            CheckSprintInput();
            CheckCrouchInput();

            CheckCancelInput();
            CheckEnterInput();
            CheckTabInput();
            CheckInteractInput();
            CheckPrevAndNextInput();

            CheckNumPadInput();
            
            CheckReload();
            CheckMouseInput();
        }


        private void CheckMoveInput()
        {
            float x = Input.GetAxis("Horizontal");
            float y = Input.GetAxis("Vertical");
            inputValue = new Vector2(x, y);

            EventBus.Instance.OnMove?.Invoke(inputValue);
        }

        private void CheckSprintInput()
        {
            isSprint = Input.GetButton("Fire3");

            EventBus.Instance.OnSprint?.Invoke(isSprint);
        }

        private void CheckCrouchInput()
        {
            if (Input.GetKeyDown(KeyCode.C) == false) return;

            isCrouch = !isCrouch;
            EventBus.Instance.OnCrouch?.Invoke(isCrouch);
        }

        private void CheckCancelInput()
        {
            isCancel = Input.GetKeyDown(KeyCode.Escape);

            if (isCancel) EventBus.Instance.OnCancel?.Invoke();
        }

        private void CheckEnterInput()
        {
            isEnter = Input.GetKeyDown(KeyCode.Return);

            if (isEnter) EventBus.Instance.OnEnter?.Invoke();
        }

        private void CheckTabInput()
        {
            isTap = Input.GetKeyDown(KeyCode.Tab);

            if (isTap)
            {
                isToggledTab = !isToggledTab;
                EventBus.Instance.OnTab?.Invoke();
                EventBus.Instance.OnToggledTab?.Invoke(isToggledTab);
            }
        }

        private void CheckInteractInput()
        {
            isInteracting = Input.GetKey(KeyCode.G);

            EventBus.Instance.OnInteracting?.Invoke(isInteracting);
        }

        private void CheckPrevAndNextInput()
        {
            isPrev = Input.GetKeyDown(KeyCode.Q);
            isNext = Input.GetKeyDown(KeyCode.E);

            if (isPrev) EventBus.Instance.OnPrev?.Invoke();
            if (isNext) EventBus.Instance.OnNext?.Invoke();
        }

        private void CheckNumPadInput()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) EventBus.Instance.OnNumInput?.Invoke(1);
            else if (Input.GetKeyDown(KeyCode.Alpha2)) EventBus.Instance.OnNumInput?.Invoke(2);
            else if (Input.GetKeyDown(KeyCode.Alpha3)) EventBus.Instance.OnNumInput?.Invoke(3);
            else if (Input.GetKeyDown(KeyCode.Alpha4)) EventBus.Instance.OnNumInput?.Invoke(4);
        }

        private void CheckReload()
        {
            if (Input.GetKeyDown(KeyCode.R)) EventBus.Instance.OnReload?.Invoke();
        }

        private void CheckMouseInput()
        {
            if (Input.GetMouseButtonDown(0)) EventBus.Instance.OnPrimary?.Invoke();
            else
            {
                isPrimary = Input.GetMouseButton(0);
                EventBus.Instance.OnPrimaryContinue?.Invoke(isPrimary);
            }
            
            if (Input.GetMouseButtonDown(1)) EventBus.Instance.OnSecondary?.Invoke();
            else
            {
                isSecondary = Input.GetMouseButton(1);
                EventBus.Instance.OnSecondaryContinue?.Invoke(isSecondary);
            }
        }
    }
}