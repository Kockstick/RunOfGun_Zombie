using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntityShadow : Shadow
{
    private void Start()
    {
        float distToPlayer = Vector3.Distance(transform.position, player.transform.position);
        SetEmission((sizeLight - distToPlayer) / smooth);
    }

    protected override void getMaterial()
    {
        material = GetComponent<SkinnedMeshRenderer>().material;
    }
}
