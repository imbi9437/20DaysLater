//using RootMotion.Demos;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class MeleeWeapon : MonoBehaviour
//{
//    [SerializeField] private enum Type { Melee, Range };
//    [SerializeField] private Type type;
//    [SerializeField] private int damage;
//    [SerializeField] private float rate;
//    [SerializeField] private MeshCollider meleeArea;
//    [SerializeField] private TrailRenderer trailEffect;

//    public void Use()
//    {
//        if(type == Type.Melee)
//        {
//            StopCoroutine("Swing");
//            StartCoroutine("Swing");
//        }
//    }

//    IEnumerator Swing()
//    {
//        yield return new WaitForSeconds(0.1f);
//        meleeArea.enabled = true;
//        trailEffect.enabled = true;

//        yield return new WaitForSeconds(0.3f);
//        meleeArea.enabled = false;

//        yield return new WaitForSeconds(0.3f);
//        trailEffect.enabled = false;
//    }
//}
