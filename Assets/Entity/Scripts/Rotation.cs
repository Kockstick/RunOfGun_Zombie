using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : MonoBehaviour
{
    [SerializeField] private float speedRotation = 10;

    private Vector3 target;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        var targetDir = target - transform.position;
        targetDir.y = 0;

        if (targetDir == Vector3.zero)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(targetDir);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * speedRotation);
        //rb.MoveRotation(Quaternion.Lerp(rb.rotation, targetRotation, speedRotation * Time.fixedDeltaTime));
    }

    public void SetTargetPos(Vector3 pos)
    {
        target = pos;
    }
}
