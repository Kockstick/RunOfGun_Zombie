using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shotgun : Weapon
{
    [SerializeField] private int bulletCount = 7;

    public override void Shoot()
    {
        if (currentAmmo <= 0 || isReloading)
            return;
        if (Time.time - lastShootTime < 1 / fireRate)
            return;

        currentAmmo--;

        if (burrel == null)
            return;

        for (int i = 0; i < bulletCount; i++)
        {
            Instantiate(fireEffect, burrel.position, burrel.rotation, burrel);
            animator.SetTrigger("Shoot");
            lastShootTime = Time.time;

            Vector3 rayOrigin = burrel.position;

            var spreadV3 = Vector3.zero;

            if (parent.movement.isMove)
                spreadV3 = Random.insideUnitSphere * spreadInMove;
            else
                spreadV3 = Random.insideUnitSphere * spread;

            Vector3 direction = transform.forward + spreadV3;

            Vector3 hitPoint = rayOrigin + Vector3.Normalize(direction) * 100;

            if (Physics.Raycast(rayOrigin, direction, out RaycastHit hit, float.MaxValue, layerMask))
            {
                hitPoint = hit.point;

                var target = hit.transform;
                if (target.parent != null)
                    target = target.parent;

                if (target != null)
                {
                    if (target.TryGetComponent(out Entity entity))
                    {
                        if (parent != entity)
                        {
                            if (entity as Lure == null)
                            {
                                entity.SetDamage(parent);
                                Instantiate(bloodEffect, hit.point, transform.rotation);
                            }
                        }
                    }
                }
            }

            var trace = Instantiate(this.trace, burrel.position, burrel.rotation).GetComponent<Trace>();
            trace.SetEndPoint(hitPoint);
        }

        if (currentAmmo <= 0)
            Reload();
    }
}
