using Manager;
using RootMotion.Demos;
using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    public Animator animator;
    public CharacterController controller;

    public int gunLayerIndex = 1; // GunLayer의 인덱스
    private bool gunLayerActive = false; // 현재 GunLayer가 활성화되어 있는지

    public int meleeLayerIndex = 2;
    private bool meleeLayerActive = false;

    void Update()
    {
        HandleGunLayerToggle(); // GunLayer 토글 처리
        HandleMeleeLayerToggle(); // MeleeLayer 토글 처리
    }

    void Start()
    {
        gunLayerIndex = animator.GetLayerIndex("GunLayer");
        meleeLayerIndex = animator.GetLayerIndex("MeleeLayer");
    }


    void HandleGunLayerToggle()
    {
        if (Input.GetKeyDown(KeyCode.G)) // G 키로 토글
        {
            gunLayerActive = !gunLayerActive;
            animator.SetLayerWeight(gunLayerIndex, gunLayerActive ? 1f : 0f);
            Debug.Log($"GunLayer {(gunLayerActive ? "활성화" : "비활성화")}");
        }
    }

    void HandleMeleeLayerToggle()
    {
        if (Input.GetKeyDown(KeyCode.H)) // H 키로 토글
        {
            meleeLayerActive = !meleeLayerActive;
            animator.SetLayerWeight(meleeLayerIndex, meleeLayerActive ? 1f : 0f);
            Debug.Log($"MeleeLayer {(meleeLayerActive ? "활성화" : "비활성화")}");
        }
    }

}
