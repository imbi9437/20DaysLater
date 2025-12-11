using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewMouseAim : MonoBehaviour
{
    public LayerMask interactLayer;

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); // 마우스 커서 위치 기준 Ray

        Vector3 pos;
        if (Physics.Raycast(ray, out RaycastHit hit, 100, interactLayer))
        {
            // 마우스 커서가 가리키는 물체에 Ray가 닿았을 경우
            pos = hit.point;
        }
        else
        {
            // 아무것도 없을 경우, 마우스 커서 방향으로 100 거리만큼 떨어진 지점
            pos = ray.origin + (ray.direction * 100);
        }

        transform.position = pos;
    }
}

