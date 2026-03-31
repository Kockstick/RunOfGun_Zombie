using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDB : MonoBehaviour
{
    [SerializeField] private List<Weapon> weapons = new List<Weapon>();
    private static List<Weapon> _weapons = new List<Weapon>();

    private void Awake()
    {
        for (int i = 0; i < weapons.Count; i++)
        {
            weapons[i].index = i;
        }
        _weapons = weapons;
    }

    public static Weapon GetNextWeapon(Weapon weapon)
    {
        var index = weapon.index;
        index++;

        if (_weapons.Count <= index)
            return null;

        return _weapons[index];
    }

    public static Weapon GetNewWeapon(Weapon weapon) =>
        _weapons[weapon.index];

    public static Weapon GetStartWeapon() =>
        _weapons[0];
}
