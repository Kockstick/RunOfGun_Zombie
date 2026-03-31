using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Shadow : MonoBehaviour
{
    [SerializeField] protected float sizeLight = 8.65f;
    [SerializeField] protected float smooth = 7;

    protected Material material;

    private Player _player;
    public Player player
    {
        get
        {
            if (_player == null)
                _player = FindObjectOfType<Player>();

            return _player;
        }
        set
        {
            _player = value;
        }
    }

    private void Awake()
    {
        getMaterial();
    }

    private void FixedUpdate()
    {
        if (player == null)
            return;

        float distToPlayer = Vector3.Distance(transform.position, player.transform.position);
        SetEmission((sizeLight - distToPlayer) / smooth);
    }

    protected abstract void getMaterial();

    protected void SetEmission(float e)
    {
        if (material == null)
            return;

        e = Mathf.Clamp01(e);
        material.SetColor("_EmissionColor", new Color(e, e, e));
    }
}
