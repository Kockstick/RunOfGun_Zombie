using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BotController))]
public class Bot : Entity
{
    [SerializeField] private float speed = 0.5f;
    [SerializeField] private int damage = 15;

    [SerializeField] [Range(0, 100)] private int chansOfCoin = 10;
    [SerializeField] private Coin coinPref;

    public BotTargetManager targetManager { get; set; }

    private BotFight botFight;

    private void Start()
    {
        movement.agent.speed *= speed;
        botFight = GetComponent<BotFight>();
    }

    protected override void setHealth(int health)
    {

    }

    protected override void OnDie()
    {
        int randValue = Random.Range(0, 100);
        if(chansOfCoin > randValue)
            Instantiate(coinPref, transform.position, Quaternion.identity);
        SpavnManager.OnDie(this);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    public override void OnKill(Entity entity)
    {
        targetManager.updateTarget();
        killCount++;
    }

    public override int GetDamage() =>
        damage;
}
