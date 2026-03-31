using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity
{
    private int _coins = 1000;
    public int coins
    {
        get
        {
            return _coins;
        }
        set
        {
            _coins = value;
            gameHUD.coins = value;
        }
    }

    private Weapon _weapon;
    public Weapon weapon
    {
        get
        {
            return _weapon;
        }
        set
        {
            if (weapon != null)
            {
                LArm.parent = transform;
                RArm.parent = transform;
                Destroy(weapon.gameObject);
            }

            if (value == null)
                return;

            _weapon = Instantiate(value, transform).GetComponent<Weapon>();
            weapon.transform.localPosition = value.transform.position;

            weapon.parent = this;
            movement.SetSpeed(weapon.speedMove);

            gameHUD.weapon = weapon;
        }
    }

    private GameHUD _gameHUD;
    public GameHUD gameHUD
    {
        get
        {
            if (_gameHUD != null)
                return _gameHUD;

            _gameHUD = FindObjectOfType<GameHUD>();
            return _gameHUD;
        }
    }

    private void Start()
    {
        weapon = GameDB.GetStartWeapon();
    }

    protected override void setHealth(int health)
    {
        gameHUD.health = health;
    }

    protected override void OnDie()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    public override void OnKill(Entity entity)
    {
        killCount++;
    }

    public override int GetDamage() =>
        weapon.GetDamage();
}
