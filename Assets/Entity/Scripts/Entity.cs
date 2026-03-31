using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public abstract class Entity : MonoBehaviour
{
    public string name;

    private int _health = 100;
    public int health
    {
        get
        {
            return _health;
        }
        set
        {
            _health = value;
            setHealth(value);
        }
    }

    private int _killCount;
    public int killCount
    {
        get
        {
            return _killCount;
        }
        protected set
        {
            _killCount = value;
        }
    }

    public int deadCount { get; private set; }

    public Movement movement { get; private set; }

    public Transform LArm;
    public Transform RArm;

    [SerializeField] private Ragdoll ragdoll;
    [SerializeField] private GroundShadow groundShadow;

    private void Awake()
    {
        movement = GetComponent<Movement>();
    }

    public void SetDamage(Entity entity)
    {
        var damage = entity.GetDamage();

        health -= damage;
        if(health < 0)
            health = 0;
        if (health == 0)
            die(entity);
    }

    public void SetDamage(int damage)
    {
        health -= damage;
        if (health < 0)
            health = 0;
        if (health <= 0)
            die();
    }

    protected abstract void setHealth(int health);

    private void die(Entity killer = null)
    {
        if(killer != null)
            killer.OnKill(this);
        removeCollider();

        spavnRagdoll(killer);

        groundShadow.transform.parent = null;
        groundShadow.Remove();

        deadCount++;
        killCount = 0;
        health = 100;

        OnDie();
    }

    private void removeCollider()
    {
        var collider = transform.Find("Collider").gameObject;
        if(collider != null)
            Destroy(collider);
    }

    private void spavnRagdoll(Entity killer = null)
    {
        if (ragdoll != null && movement != null)
        {
            var velocity = movement.agent.velocity * 2;
            if (killer != null)
                velocity = movement.agent.velocity + killer.transform.forward * 2;

            Ragdoll ragdoll = Instantiate(this.ragdoll, transform.position, transform.rotation).GetComponent<Ragdoll>();
            ragdoll.SetVelocity(velocity);
            ragdoll = null;
        }
    }

    protected abstract void OnDie();

    public abstract void OnKill(Entity entity);

    public abstract int GetDamage();
}
