using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC_Animator : MonoBehaviour
{
    Animator animator;
    private float during = 0.2f;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //≤‚ ‘”√
        //if (Input.GetKeyDown(KeyCode.K))
        //    TalkingAction1();
        //if (Input.GetKeyDown(KeyCode.L))
        //    TalkingAction2();
    }

    public void TalkingAction1()
    {
        animator.SetBool("isTalking", true);
        Invoke("fun1", during);
    }

    public void TalkingAction2()
    {
        animator.SetBool("isTalking2", true);
        Invoke("fun2", during);
    }

    private void fun1()
    {
        animator.SetBool("isTalking", false);
    }

    private void fun2()
    {
        animator.SetBool("isTalking2", false);
    }
}
