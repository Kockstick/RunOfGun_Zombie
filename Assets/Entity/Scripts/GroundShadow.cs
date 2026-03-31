using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundShadow : MonoBehaviour
{
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Remove()
    {
        animator.SetTrigger("Remove");
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }
}
