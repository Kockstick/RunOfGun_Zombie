using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    [SerializeField] private List<Rigidbody> body;

    private float time;
    [SerializeField] private float lifeTime = 1;
    [SerializeField] private float speedRemove = 1;

    private Material material;
    [SerializeField] private SkinnedMeshRenderer meshRenderer;

    private void Awake()
    {
        material = meshRenderer.material;
    }

    private void Start()
    {
        time = Time.time;
    }

    private void FixedUpdate()
    {
        if (Time.time - time < lifeTime)
            return;

        material.color = new Color(material.color.r, material.color.g, material.color.b, material.color.a - speedRemove);
        if(material.color.a <= 0)
            Destroy(gameObject);
    }

    public void SetVelocity(Vector3 velocity)
    {
        foreach(var item in body)
        {
            item.linearVelocity = velocity;
        }
    }
}
