using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotFight : MonoBehaviour
{
    private bool canFight = true;

    private Entity parent;
    private Animator animator;

    public List<Entity> enemys = new List<Entity>();

    private void Awake()
    {
        parent = GetComponent<Entity>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (enemys.Count == 0)
            return;

        if (!canFight)
            return;

        canFight = false;
        animator.SetTrigger("Fight");
    }

    private void OnFight()
    {
        try
        {
            for (int i = 0; i < enemys.Count; i++)
            {
                Entity entity = enemys[i];
                if(entity == null)
                {
                    enemys.RemoveAt(i--);
                    continue;
                }
                entity.SetDamage(parent);
            }
        }
        catch { }
    }

    private void OnEndFight()
    {
        canFight = true;
    }
}
