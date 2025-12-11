using System.Collections;
using UnityEngine;

public class WeaponBackSwap : MonoBehaviour
{
    [System.Serializable]
    public class Weapon
    {
        public GameObject weaponObject;
        public Transform backPosition;
        public Transform handPosition;
        public float swapTime = 0.6f;
    }

    [Header("1번 무기 (근접)")]
    public Weapon meleeWeapon; // 근접무기 (오른쪽 등)

    [Header("2번 무기 (원거리)")]
    public Weapon rangedWeapon; // 원거리무기 (왼쪽 등)

    [Header("애니메이터")]
    public Animator animator;

    [Header("레이어 설정")]
    public int idleMoveLayerIndex = 0;
    public int meleeLayerIndex = 1; // 근접 레이어
    public int gunLayerIndex = 2;   // 원거리 레이어

    private bool isMeleeMode = true; // 시작 시 근접무기 사용
    private bool isSwapping = false;

    void Start()
    {
        InitializeWeapons();
        EquipWeaponImmediate(meleeWeapon);
        
        // 레이어 설정: IdleMove만 활성화
        animator.SetLayerWeight(idleMoveLayerIndex, 1f);
        animator.SetLayerWeight(meleeLayerIndex, 0f);
        animator.SetLayerWeight(gunLayerIndex, 0f);

    }

    void InitializeWeapons()
    {
        // 무기 초기 위치 설정
        meleeWeapon.weaponObject.transform.SetParent(meleeWeapon.backPosition);
        meleeWeapon.weaponObject.transform.localPosition = Vector3.zero;
        meleeWeapon.weaponObject.transform.localRotation = Quaternion.identity;
        meleeWeapon.weaponObject.SetActive(false);

        rangedWeapon.weaponObject.transform.SetParent(rangedWeapon.backPosition);
        rangedWeapon.weaponObject.transform.localPosition = Vector3.zero;
        rangedWeapon.weaponObject.transform.localRotation = Quaternion.identity;
        rangedWeapon.weaponObject.SetActive(false);
    }

    void SetLayerWeights(bool meleeActive)
    {
        animator.SetLayerWeight(meleeLayerIndex, meleeActive ? 1f : 0f);
        animator.SetLayerWeight(gunLayerIndex, meleeActive ? 0f : 1f);
    }

    void Update()
    {
        if (isSwapping) return;
    }

    void EquipWeaponImmediate(Weapon weapon)
    {
        weapon.weaponObject.SetActive(true);
        weapon.weaponObject.transform.SetParent(weapon.handPosition);
        weapon.weaponObject.transform.localPosition = Vector3.zero;
        weapon.weaponObject.transform.localRotation = Quaternion.identity;
    }
}