using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotFightTrigger : MonoBehaviour
{
    private BotFight fight;

    private void Awake()
    {
        fight = transform.parent.GetComponent<BotFight>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.parent == null)
            return;
        if (!other.transform.parent.TryGetComponent(out Entity entity))
            return;
        if (entity as Bot != null)
            return;

        if (!fight.enemys.Contains(entity))
            fight.enemys.Add(entity);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.parent == null)
            return;
        if (!other.transform.parent.TryGetComponent(out Entity entity))
            return;
        if (entity as Bot != null)
            return;

        if (fight.enemys.Contains(entity))
            fight.enemys.Remove(entity);
    }
}
