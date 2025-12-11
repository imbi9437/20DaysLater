using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    [Header("References")]
    public GameObject currentWeapon; // FireAxe 할당
    public Transform weaponHandPos; // 오른손 위치
    public Transform weaponHolsterPos; // 등 뒤 위치
    public Animator animator;

    [Header("Settings")]
    public float switchTime = 0.5f;

    private bool isEquipped = false;
    private bool isSwitching = false;

    void Start()
    {
        // 시작 시 무기 수납 상태로 초기화
        HolsterWeaponImmediate();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && !isSwitching)
        {
            ToggleWeapon();
        }
    }

    void ToggleWeapon()
    {
        if (isEquipped)
        {
            StartCoroutine(HolsterWeapon());
        }
        else
        {
            StartCoroutine(DrawWeapon());
        }
    }

    IEnumerator DrawWeapon()
    {
        isSwitching = true;

        // 무기 활성화 (비활성화 상태일 수 있음)
        currentWeapon.SetActive(true);

        animator.SetTrigger("Draw");

        float elapsedTime = 0f;
        Vector3 startPos = weaponHolsterPos.position;
        Quaternion startRot = weaponHolsterPos.rotation;

        while (elapsedTime < switchTime)
        {
            float t = elapsedTime / switchTime;
            currentWeapon.transform.position = Vector3.Lerp(startPos, weaponHandPos.position, t);
            currentWeapon.transform.rotation = Quaternion.Slerp(startRot, weaponHandPos.rotation, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 최종 위치 고정
        AttachToHand();
        isEquipped = true;
        isSwitching = false;
    }

    IEnumerator HolsterWeapon()
    {
        isSwitching = true;
        animator.SetTrigger("Holster");

        float elapsedTime = 0f;
        Vector3 startPos = currentWeapon.transform.position;
        Quaternion startRot = currentWeapon.transform.rotation;

        while (elapsedTime < switchTime)
        {
            float t = elapsedTime / switchTime;
            currentWeapon.transform.position = Vector3.Lerp(startPos, weaponHolsterPos.position, t);
            currentWeapon.transform.rotation = Quaternion.Slerp(startRot, weaponHolsterPos.rotation, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // 최종 위치 고정
        AttachToHolster();
        isEquipped = false;
        isSwitching = false;
    }

    void AttachToHand()
    {
        currentWeapon.transform.SetParent(weaponHandPos);
        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;
    }

    void AttachToHolster()
    {
        currentWeapon.transform.SetParent(weaponHolsterPos);
        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;
    }

    // 즉시 수납 (시작 시 사용)
    void HolsterWeaponImmediate()
    {
        currentWeapon.transform.SetParent(weaponHolsterPos);
        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;
        isEquipped = false;
    }
}