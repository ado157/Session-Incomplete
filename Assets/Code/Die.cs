using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Die : MonoBehaviour
{
    //挂在Enemy物体上测试，按T测试死亡动画
    public Animator anim;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            anim.SetTrigger("Death");
            Debug.Log("手动按下T触发Death");
        }
    }
}
