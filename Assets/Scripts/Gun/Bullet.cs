using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("설정")]
    public float lifeTime = 3f; // 총알 생존 시간 (기본: 3초)
    public float speed = 50f;   // 탄속

    void Start()
    {
        // 3초 후 자동 파괴
        Destroy(gameObject, lifeTime);

        // 물리 속도 적용 (기존 방식 유지)
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = transform.forward * speed;
        }
    }

    // (옵션) 벽 충돌 시 즉시 파괴
    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}