using UnityEngine;

public class MeleeWeapons : MonoBehaviour
{
    [Header("데미지 설정")]
    public int damage = 10;
    

    private void OnTriggerEnter(Collider other)
    {
        // 적 태그 확인
        if (other.CompareTag("Enemy"))
        {
            // Enemy 스크립트가 붙어 있는지 확인
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Debug.Log("적이 공격 당했습니다.");
            }
        }
    }

}

