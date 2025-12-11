using UnityEngine;
using TMPro;

public class ProjectileGunTutorial : MonoBehaviour
{
    [Header("Bullet")]
    public GameObject bullet;
    public float shootForce = 40f;
    public float upwardForce = 5f;

    [Header("Gun Stats")]
    public float timeBetweenShooting = 0.1f;
    public float spread = 0.1f;
    public float reloadTime = 1.5f;
    public float timeBetweenShots = 0.1f;
    public int magazineSize = 30;
    public int bulletsPerTap = 1;
    public bool allowButtonHold = true;

    private int bulletsLeft, bulletsShot;
    private bool shooting, readyToShoot = true, reloading;

    [Header("References")]
    public Camera fpsCam;
    public Transform attackPoint;

    [Header("Effects")]
    public GameObject muzzleFlash;
    public TextMeshProUGUI ammunitionDisplay;

    private void Awake()
    {
        bulletsLeft = magazineSize;
        readyToShoot = true;
    }

    private void Update()
    {
        MyInput();

        if (ammunitionDisplay != null)
            ammunitionDisplay.SetText(bulletsLeft / bulletsPerTap + " / " + magazineSize / bulletsPerTap);
    }

    private void MyInput()
    {
        shooting = allowButtonHold ? Input.GetKey(KeyCode.Mouse0) : Input.GetKeyDown(KeyCode.Mouse0);

        // 수정된 부분: 자동 재장전 조건 변경
        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !reloading)
            Reload();

        // 수정된 부분: 총알이 없을 때만 재장전
        if (readyToShoot && shooting && !reloading && bulletsLeft <= 0 && magazineSize > 0)
            Reload();

        // 수정된 부분: 발사 조건 명확화
        if (readyToShoot && shooting && !reloading && bulletsLeft > 0)
        {
            bulletsShot = 0;
            Shoot();
        }
    }

    private void Shoot()
    {
        readyToShoot = false;

        // 레이캐스트로 목표 지점 결정
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Vector3 targetPoint = Physics.Raycast(ray, out RaycastHit hit) ? hit.point : ray.GetPoint(100);

        Vector3 directionWithoutSpread = targetPoint - attackPoint.position;
        Vector3 directionWithSpread = directionWithoutSpread +
                                    new Vector3(Random.Range(-spread, spread),
                                              Random.Range(-spread, spread),
                                              0);

        // 총알 생성 및 발사
        GameObject currentBullet = Instantiate(bullet, attackPoint.position, Quaternion.identity);
        currentBullet.transform.forward = directionWithSpread.normalized;

        Rigidbody rb = currentBullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(directionWithSpread.normalized * shootForce, ForceMode.Impulse);
            rb.AddForce(fpsCam.transform.up * upwardForce, ForceMode.Impulse);
        }
        else
        {
            Debug.LogError("Bullet prefab is missing Rigidbody component!");
        }

        // 이펙트 생성
        if (muzzleFlash != null)
            Instantiate(muzzleFlash, attackPoint.position, Quaternion.identity);

        bulletsLeft--;
        bulletsShot++;

        Invoke(nameof(ResetShot), timeBetweenShooting);

        // 연사 기능
        if (bulletsShot < bulletsPerTap && bulletsLeft > 0)
            Invoke(nameof(Shoot), timeBetweenShots);
    }

    private void ResetShot()
    {
        readyToShoot = true;
    }

    private void Reload()
    {
        if (!reloading)
        {
            reloading = true;
            Invoke(nameof(ReloadFinished), reloadTime);
        }
    }

    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;
        reloading = false;
    }
}