using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    [SerializeField] private float smooth = 3;

    private Player _target;
    public Player target
    {
        get
        {
            if(_target == null)
                _target = FindObjectOfType<Player>();

            return _target;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        var lerp = smooth * Time.deltaTime;
        transform.position = Vector3.Lerp(transform.position, target.transform.position, lerp);
    }
}
