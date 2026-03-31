using UnityEngine;

public class Gun : Weapon
{
    [SerializeField] private int penetration = 1;

    public override void Shoot()
    {
        if (currentAmmo <= 0 || isReloading)
            return;
        if (Time.time - lastShootTime < 1 / fireRate)
            return;

        currentAmmo--;

        if (burrel == null)
            return;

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

        for (int i = 1; i <= penetration; i++)
        {
            if (Physics.Raycast(rayOrigin, direction, out RaycastHit hit, float.MaxValue, layerMask))
            {
                if (i == penetration)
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
                            if(entity as Lure == null)
                            {
                                entity.SetDamage(parent);
                                Instantiate(bloodEffect, hit.point, transform.rotation);
                            }
                        }
                    }
                }
            }
        }

        var trace = Instantiate(this.trace, burrel.position, burrel.rotation).GetComponent<Trace>();
        trace.SetEndPoint(hitPoint);

        if (currentAmmo <= 0)
            Reload();
    }
}
