using System.Collections;
using UnityEngine;

public class UnifiedWeaponSwap : MonoBehaviour
{
    [System.Serializable]
    public class WeaponSet
    {
        public GameObject weaponObject;
    }

    [Header("원거리 무기 (1~7)")]
    public WeaponSet[] rangedWeapons;

    [Header("근접 무기 (1~7)")]
    public WeaponSet[] meleeWeapons;

    [Header("애니메이터")]
    public Animator animator;

    [Header("레이어 인덱스")]
    public int gunLayerIndex = 1;
    public int meleeLayerIndex = 2;

    private int currentWeaponIndex = 0;
    private bool isMeleeMode = false; // 시작은 원거리
    private bool isSwapping = false;

    void Start()
    {
        SetLayerWeights(false);
        SwapWeaponImmediate(0, false); // 시작 시 0번 원거리 무기
    }

    void Update()
    {
        if (isSwapping) return;

        // 모드 전환
        if (Input.GetKeyDown(KeyCode.G)) SetWeaponMode(false); // GunLayer
        if (Input.GetKeyDown(KeyCode.H)) SetWeaponMode(true);  // MeleeLayer

        // 무기 교체 (1~7)
        if (Input.GetKeyUp(KeyCode.Alpha1)) TrySwapWeapon(0);
        if (Input.GetKeyUp(KeyCode.Alpha2)) TrySwapWeapon(1);
        if (Input.GetKeyUp(KeyCode.Alpha3)) TrySwapWeapon(2);
        if (Input.GetKeyUp(KeyCode.Alpha4)) TrySwapWeapon(3);
        if (Input.GetKeyUp(KeyCode.Alpha5)) TrySwapWeapon(4);
        if (Input.GetKeyUp(KeyCode.Alpha6)) TrySwapWeapon(5);
        if (Input.GetKeyUp(KeyCode.Alpha7)) TrySwapWeapon(6);
    }

    private void SetWeaponMode(bool meleeMode)
    {
        if (isMeleeMode == meleeMode)
        {
            // 같은 모드라도 즉시 표시
            SwapWeaponImmediate(currentWeaponIndex, meleeMode);
            return;
        }

        isMeleeMode = meleeMode;
        SetLayerWeights(meleeMode);

        // 모드 전환 시 즉시 무기 표시
        SwapWeaponImmediate(currentWeaponIndex, meleeMode);
    }

    private void SetLayerWeights(bool meleeActive)
    {
        animator.SetLayerWeight(gunLayerIndex, meleeActive ? 0f : 1f);
        animator.SetLayerWeight(meleeLayerIndex, meleeActive ? 1f : 0f);
    }

    private void TrySwapWeapon(int index)
    {
        WeaponSet[] currentSet = isMeleeMode ? meleeWeapons : rangedWeapons;

        if (index < 0 || index >= currentSet.Length) return;
        if (currentSet[index].weaponObject == null) return;
        if (index == currentWeaponIndex) return;

        StartCoroutine(SwapWeapon(index));
    }

    private IEnumerator SwapWeapon(int index)
    {
        isSwapping = true;

        // 애니메이션 트리거
        if (isMeleeMode) animator.SetTrigger("DoSwap2");
        else animator.SetTrigger("DoSwap");

        yield return new WaitForSeconds(0.2f); // 연출 대기

        SwapWeaponImmediate(index, isMeleeMode);

        yield return new WaitForSeconds(0.2f);
        isSwapping = false;
    }

    private void SwapWeaponImmediate(int index, bool meleeMode)
    {
        currentWeaponIndex = index;

        // 모든 무기 비활성화
        foreach (var set in rangedWeapons)
            if (set.weaponObject) set.weaponObject.SetActive(false);
        foreach (var set in meleeWeapons)
            if (set.weaponObject) set.weaponObject.SetActive(false);

        // 현재 모드의 선택 무기 활성화
        var currentSet = meleeMode ? meleeWeapons : rangedWeapons;
        if (index >= 0 && index < currentSet.Length && currentSet[index].weaponObject)
        {
            currentSet[index].weaponObject.SetActive(true);
        }
    }
}
