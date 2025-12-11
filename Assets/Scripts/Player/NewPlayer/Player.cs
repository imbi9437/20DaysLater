using System;
using UnityEngine;

namespace Player.NewPlayer
{
    [Obsolete]
    public class Player : MonoBehaviour
    {
        public float speed;
        public GameObject[] weapons;
        public bool[] hasWeapons;

        float xAxis;
        float yAxis;

        bool wDown;
        bool jDown;
        bool iDown;
        bool sDown1;
        bool sDown2;    
        bool sDown3;

        bool isJump;
        bool isDodge;

        Vector3 moveVec;
        Vector3 dodgeVec;

        Rigidbody rigid;
        Animator animator;

        GameObject nearObject;

        void Awake()
        {
            rigid = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();

        }

        void Update()
        {
            GetInput();
            Move();
            Turn();
            Jump();
            Dodge();
            DodgeOut(); 
            Swap();
        }

        void GetInput()
        {
            xAxis = Input.GetAxisRaw("Horizontal");
            yAxis = Input.GetAxisRaw("Vertical");
            wDown = Input.GetButton("Walk");
            jDown = Input.GetButtonDown("Jump");
            iDown = Input.GetButtonDown("Interation");
            sDown1 = Input.GetButtonDown("Swap1");
            sDown1 = Input.GetButtonDown("Swap2");
            sDown1 = Input.GetButtonDown("Swap3");
        }

        void Move()
        {
            moveVec = new Vector3(xAxis,0,yAxis).normalized;

            if (isDodge)
                moveVec = dodgeVec;

            transform.position += moveVec * speed *(wDown ? 0.3f : 1f) * Time.deltaTime;

            animator.SetBool("Sprint", moveVec != Vector3.zero);
            animator.SetBool("Walk", wDown);
        }

        void Turn()
        {
            transform.LookAt(transform.position + moveVec);
        }

        void Jump()
        {
            if (jDown && moveVec == Vector3.zero && !isJump && !isDodge)
            {
                rigid.AddForce(Vector3.up * 15, ForceMode.Impulse);
                animator.SetBool("isJump", true);
                animator.SetTrigger("doJump");
                isJump = true;
            }
        }

        void Dodge()
        {
            if(jDown && moveVec != Vector3.zero && !isJump && !isDodge)
            {
                dodgeVec = moveVec;
                speed *= 2;
                animator.SetTrigger("doDodge");
                isDodge = true;

                Invoke("DodgeOut", 0.5f);
            }
        }
        void DodgeOut()
        {
            speed *= 0.5f;
            isDodge = false;
        }

        void Swap()
        {
            int weaponIndex = -1;
            if (sDown1) weaponIndex = 0;
            if (sDown2) weaponIndex = 1;
            if (sDown3) weaponIndex = 2;

            if ((sDown1 || sDown2 || sDown3) && !isJump && !isDodge) {
                weapons[weaponIndex].SetActive(true);
            }
        }
        //void Interation()
        //{
        //    if(iDown && nearObject != null && !isJump && !isDodge)
        //    {
        //        if(nearObject.tag == "Weapon")
        //        {
        //            Item item = nearObject.GetComponent<Item>();
        //            int weaponIndex = item.value;
        //            hasWeapons[weaponIndex] = true;

        //            Destroy(nearObject);
        //        }
        //    }
        //}
    }
}
