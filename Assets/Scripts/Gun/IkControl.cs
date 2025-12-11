using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IKController : MonoBehaviour
{
    public Gun[] guns;
    //public TargetFollower ikTarget;
    //public TargetFollower ikHint;
    public Animator anim;

    private Gun currentGun;
    private int pendingGunIndex = -1;
    private bool isSwapping = false;

    private void Start()
    {
        ChangeGunImmediate(0); // 초기 무기 설정
    }

    private void Update()
    {
        if (isSwapping) return; // 교체 중에는 입력 무시

        if (Input.GetKeyUp(KeyCode.Alpha1)) TrySwapGun(0);
        if (Input.GetKeyUp(KeyCode.Alpha2)) TrySwapGun(1);
        if (Input.GetKeyUp(KeyCode.Alpha3)) TrySwapGun(2);
        if (Input.GetKeyUp(KeyCode.Alpha4)) TrySwapGun(3);
        if (Input.GetKeyUp(KeyCode.Alpha5)) TrySwapGun(4);
        if (Input.GetKeyUp(KeyCode.Alpha6)) TrySwapGun(5);
        if (Input.GetKeyUp(KeyCode.Alpha7)) TrySwapGun(6);
    }

    void TrySwapGun(int index)
    {
        if (index == GetCurrentGunIndex()) return;

        pendingGunIndex = index;
        isSwapping = true;
        anim.SetTrigger("DoSwap"); // 애니메이션 트리거
        Invoke(nameof(SwapOut), 0.4f); // 애니메이션 타이밍에 맞춰 교체
    }

    void SwapOut()
    {
        ChangeGunImmediate(pendingGunIndex);
        isSwapping = false;
    }

    void ChangeGunImmediate(int index)
    {
        currentGun = guns[index];

        for (int i = 0; i < guns.Length; ++i)
        {
            guns[i].gameObject.SetActive(i == index); // 선택된 무기만 활성화
        }

        //ikTarget.target = currentGun.target;
        //ikHint.target = currentGun.hint;
    }

    int GetCurrentGunIndex()
    {
        for (int i = 0; i < guns.Length; ++i)
        {
            if (guns[i] == currentGun) return i;
        }
        return -1;
    }

    //void Reset()
    //{
    //    //guns = GetComponentsInChildren<Gun>(true);
    //    ikTarget = transform.Find("Rig 1/LeftHandIK/Target").GetComponent<TargetFollower>();
    //    ikHint = transform.Find("Rig/LeftHandIK/Hint").GetComponent<TargetFollower>();
    //    anim = GetComponent<Animator>();
    //}
}
