using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyTargetMove : MonoBehaviour
{
    public LayerMask interactLayer;

    void Update()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        Vector3 pos;
        if (Physics.Raycast(ray, out RaycastHit hit, 100, interactLayer))
        {
            // ī�޶� �� 100 �Ÿ� �̳��� �ݶ��̴��� ���� ���.
            pos = hit.point; // Ray�� �ݶ��̴��� �ε��� ����
        }
        else
        {
            // �ϴ��� �Ĵٺ� ��� ó�� �ƹ��͵� ��ü�� ���� ���.
            pos = ray.origin + (ray.direction * 100);
        }

        transform.position = pos;



    }
}