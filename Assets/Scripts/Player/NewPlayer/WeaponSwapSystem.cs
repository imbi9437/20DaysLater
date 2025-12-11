using System.Collections;
using UnityEngine;

public class WeaponSwapSystem : MonoBehaviour
{
    [System.Serializable]
    public class WeaponSet
    {
        public GameObject weaponObject;
    }

    public enum WeaponMode { Idle, Ranged, Melee }

    [Header("원거리 무기 설정")]
    public WeaponSet[] rangedWeapons; // 1~7 슬롯

    [Header("근접 무기 설정")]
    public WeaponSet[] meleeWeapons;  // 1~7 슬롯

    [Header("애니메이터 설정")]
    public Animator animator;

    [Header("레이어 인덱스 설정")]
    public int idleMoveLayerIndex = 0;
    public int gunLayerIndex = 1;
    public int meleeLayerIndex = 2;

    [Header("시작 설정")]
    public WeaponMode startMode = WeaponMode.Ranged; // Idle/Ranged/Melee
    public int currentRangedIndex = 0;               // 시작 원거리 인덱스
    public int currentMeleeIndex = 0;                // 시작 근접 인덱스

    [Header("애니메이션 설정")]
    public string swapRangedStateName = "DoSwap";
    public string swapMeleeStateName = "DoSwap2";
    public string reloadTriggerName = "Reload";
    public float swapAnimationWait = 1.0f;  // 무기 교체 타이밍(초)
    public float swapInputLockExtra = 0.5f; // 여유 입력 잠금(초)
    public float reloadDuration = 3.0f;     // 재장전 대기(초)

    private WeaponMode currentMode = WeaponMode.Idle;
    private bool isSwapping = false;
    private bool isReloading = false;

    void Start()
    {
        // 초기 레이어: Idle=1, Gun=0, Melee=0
        SetLayerWeights(idle: 1f, gun: 0f, melee: 0f);

        // 에디터에서 켜둔 무기를 감지해 인덱스 동기화
        int activeRanged = IndexOfActive(rangedWeapons);
        if (activeRanged >= 0) currentRangedIndex = activeRanged;

        int activeMelee = IndexOfActive(meleeWeapons);
        if (activeMelee >= 0) currentMeleeIndex = activeMelee;

        // 시작 모드 적용
        SetMode(startMode, applyWeaponVisibility: true);
    }

    void Update()
    {
        if (isSwapping) return;

        // G키: Ranged 토글 (Ranged ↔ Idle)
        if (Input.GetKeyDown(KeyCode.G))
        {
            if (currentMode == WeaponMode.Ranged)
                SetMode(WeaponMode.Idle, applyWeaponVisibility: true);
            else
                SetMode(WeaponMode.Ranged, applyWeaponVisibility: true);
        }

        // H키: Melee 토글 (Melee ↔ Idle)
        if (Input.GetKeyDown(KeyCode.H))
        {
            if (currentMode == WeaponMode.Melee)
                SetMode(WeaponMode.Idle, applyWeaponVisibility: true);
            else
                SetMode(WeaponMode.Melee, applyWeaponVisibility: true);
        }

        // 재장전: Ranged 모드에서만
        if (Input.GetKeyDown(KeyCode.R)
            && currentMode == WeaponMode.Ranged
            && !isReloading
            && animator != null
            && animator.GetLayerWeight(gunLayerIndex) > 0.9f)
        {
            StartCoroutine(HandleReload());
        }

        // 숫자키: 현재 모드에서만 무기 교체(Idle은 무시)
        if (currentMode != WeaponMode.Idle)
        {
            if (Input.GetKeyUp(KeyCode.Alpha1)) TrySwapWeapon(0);
            if (Input.GetKeyUp(KeyCode.Alpha2)) TrySwapWeapon(1);
            if (Input.GetKeyUp(KeyCode.Alpha3)) TrySwapWeapon(2);
            if (Input.GetKeyUp(KeyCode.Alpha4)) TrySwapWeapon(3);
            if (Input.GetKeyUp(KeyCode.Alpha5)) TrySwapWeapon(4);
            if (Input.GetKeyUp(KeyCode.Alpha6)) TrySwapWeapon(5);
            if (Input.GetKeyUp(KeyCode.Alpha7)) TrySwapWeapon(6);
        }
    }

    IEnumerator HandleReload()
    {
        isReloading = true;

        if (animator != null && !string.IsNullOrEmpty(reloadTriggerName))
        {
            animator.ResetTrigger(reloadTriggerName);
            animator.SetTrigger(reloadTriggerName);
        }

        yield return new WaitForSeconds(reloadDuration);
        isReloading = false;
    }

    void SetMode(WeaponMode mode, bool applyWeaponVisibility)
    {
        if (currentMode == mode && applyWeaponVisibility)
        {
            // 같은 모드로의 중복 전환 요청이면 무시
            return;
        }

        currentMode = mode;

        switch (mode)
        {
            case WeaponMode.Idle:
                SetLayerWeights(idle: 1f, gun: 0f, melee: 0f);
                DisableAllWeapons();
                break;

            case WeaponMode.Ranged:
                SetLayerWeights(idle: 1f, gun: 1f, melee: 0f);
                if (applyWeaponVisibility) ShowSelectedWeaponOfMode(WeaponMode.Ranged);
                break;

            case WeaponMode.Melee:
                SetLayerWeights(idle: 1f, gun: 0f, melee: 1f);
                if (applyWeaponVisibility) ShowSelectedWeaponOfMode(WeaponMode.Melee);
                break;
        }
    }

    void TrySwapWeapon(int index)
    {
        WeaponSet[] set = (currentMode == WeaponMode.Melee) ? meleeWeapons : rangedWeapons;
        if (!IsValid(set, index)) return;

        int currentIndex = (currentMode == WeaponMode.Melee) ? currentMeleeIndex : currentRangedIndex;
        if (index == currentIndex) return;

        StartCoroutine(SwapWeapon(index));
    }

    IEnumerator SwapWeapon(int index)
    {
        isSwapping = true;

        // 전환 애니메이션 강제 재생
        if (animator != null)
        {
            string stateName = (currentMode == WeaponMode.Melee) ? swapMeleeStateName : swapRangedStateName;
            if (!string.IsNullOrEmpty(stateName))
                animator.Play(stateName, -1, 0f);
        }

        // 무기 교체 타이밍
        yield return new WaitForSeconds(swapAnimationWait);

        SwapWeaponImmediate(index, currentMode);

        // 입력 잠금 여유
        float unlockTime = Time.time + swapInputLockExtra;
        while (Time.time < unlockTime) yield return null;

        isSwapping = false;
    }

    void SwapWeaponImmediate(int index, WeaponMode mode)
    {
        // 인덱스 갱신
        if (mode == WeaponMode.Melee) currentMeleeIndex = index;
        else if (mode == WeaponMode.Ranged) currentRangedIndex = index;

        // 표시 업데이트
        ShowSelectedWeaponOfMode(mode);
    }

    void ShowSelectedWeaponOfMode(WeaponMode mode)
    {
        DisableAllWeapons();

        if (mode == WeaponMode.Ranged)
        {
            if (TryActivate(rangedWeapons, currentRangedIndex)) return;

            int fallback = FirstValidIndex(rangedWeapons);
            if (fallback >= 0)
            {
                currentRangedIndex = fallback;
                TryActivate(rangedWeapons, currentRangedIndex);
            }
            else
            {
                SetMode(WeaponMode.Idle, applyWeaponVisibility: true);
            }
        }
        else if (mode == WeaponMode.Melee)
        {
            if (TryActivate(meleeWeapons, currentMeleeIndex)) return;

            int fallback = FirstValidIndex(meleeWeapons);
            if (fallback >= 0)
            {
                currentMeleeIndex = fallback;
                TryActivate(meleeWeapons, currentMeleeIndex);
            }
            else
            {
                SetMode(WeaponMode.Idle, applyWeaponVisibility: true);
            }
        }
    }

    // --- 유틸리티 ---

    void SetLayerWeights(float idle, float gun, float melee)
    {
        if (animator == null) return;
        animator.SetLayerWeight(idleMoveLayerIndex, idle);
        animator.SetLayerWeight(gunLayerIndex, gun);
        animator.SetLayerWeight(meleeLayerIndex, melee);
    }

    void DisableAllWeapons()
    {
        foreach (var w in rangedWeapons)
            if (w != null && w.weaponObject != null) w.weaponObject.SetActive(false);

        foreach (var w in meleeWeapons)
            if (w != null && w.weaponObject != null) w.weaponObject.SetActive(false);
    }

    bool TryActivate(WeaponSet[] sets, int index)
    {
        if (!IsValid(sets, index)) return false;
        sets[index].weaponObject.SetActive(true);
        return true;
    }

    bool IsValid(WeaponSet[] sets, int index)
    {
        return sets != null
               && index >= 0
               && index < sets.Length
               && sets[index] != null
               && sets[index].weaponObject != null;
    }

    int IndexOfActive(WeaponSet[] sets)
    {
        if (sets == null) return -1;
        for (int i = 0; i < sets.Length; i++)
        {
            var go = sets[i]?.weaponObject;
            if (go != null && go.activeSelf) return i;
        }
        return -1;
    }

    int FirstValidIndex(WeaponSet[] sets)
    {
        if (sets == null) return -1;
        for (int i = 0; i < sets.Length; i++)
        {
            if (sets[i] != null && sets[i].weaponObject != null)
                return i;
        }
        return -1;
    }
}