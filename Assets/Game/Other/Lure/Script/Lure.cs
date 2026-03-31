using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lure : Entity
{
    [SerializeField] private int Health = 150;
    private Animator animator;

    private void Start()
    {
        health = Health;
        animator = GetComponent<Animator>();
    }

    public override int GetDamage()
    {
        return 0;
    }

    protected override void OnDie()
    {
        animator.SetTrigger("Remove");
    }

    public override void OnKill(Entity entity)
    {

    }

    protected override void setHealth(int health)
    {

    }

    private void Destroy()
    {
        Destroy(gameObject);
    }
}
