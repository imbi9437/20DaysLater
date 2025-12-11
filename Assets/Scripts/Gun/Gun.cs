using UnityEngine;

public class Gun : MonoBehaviour
{
    public Transform shootPoint;         // 총알이 나가는 위치
    public GameObject bulletPrefab;      // 총알 프리팹
    public Animator anim;                // 애니메이터 (인스펙터에서 연결하거나 자동 연결)

    private bool isAiming = false;       // 조준 상태

    void Start()
    {
        // Animator가 연결되지 않았으면 자동으로 가져오기
        if (anim == null)
            anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 우클릭을 누르고 있는 동안만 조준 상태
        isAiming = Input.GetMouseButton(1);

        // Animator에 조준 상태 전달
        if (anim != null)
        {
            anim.SetBool("IsAiming", isAiming);
        }

        // 디버그 출력
        if (isAiming)
        {
            Debug.Log("조준 중");
        }

        // 좌클릭: 조준 상태에서만 발사
        if (Input.GetMouseButtonDown(0) && isAiming)
        {
            Debug.Log("발사!");
            FireBullet();
        }
    }

    void FireBullet()
    {
        Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
    }
}