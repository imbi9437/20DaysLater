using UnityEngine;

public class WeaponColliderController : MonoBehaviour
{
    public Collider weaponCollider;
    public Animator weaponAnimator;

    // 애니메이션 상태 이름 (Animator에서 확인해야 함)
    private string swingStateName = "Swing";
    private string hardSwingStateName = "HardSwing";

    // 애니메이션 레이어 (기본은 0)
    private int animationLayer = 0;

    void Update()
    {

        // 애니메이션이 재생 중이면 입력 무시
        if (IsAnimationPlaying(swingStateName) || IsAnimationPlaying(hardSwingStateName))
        {
            return;
        }

        // 왼쪽 클릭: 일반 공격
        if (Input.GetMouseButtonDown(0))
        {
            weaponAnimator.SetTrigger("Swing");

        }

        // 오른쪽 클릭: 강한 공격
        if (Input.GetMouseButtonDown(1))
        {
            weaponAnimator.SetTrigger("HardSwing");

        }

        // 애니메이션이 재생 중인지 확인하는 메서드
        bool IsAnimationPlaying(string stateName)
        {
            if (weaponAnimator.GetCurrentAnimatorStateInfo(animationLayer).IsName(stateName) &&
                weaponAnimator.GetCurrentAnimatorStateInfo(animationLayer).normalizedTime < 1.0f)
            {
                return true;
            }
            return false;
        }
    }
}

