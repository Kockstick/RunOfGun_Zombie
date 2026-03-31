using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AmmoUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI ammo;
    [SerializeField] private GameObject reloadArrow;

    private Weapon _weapon;
    public Weapon weapon
    {
        get
        {
            return _weapon;
        }
        set
        {
            _weapon = value;
            weapon.ammoListener = this;
        }
    }

    public bool isReloading
    {
        set
        {
            if(value)
            {
                ammo.gameObject.SetActive(false);
                reloadArrow.SetActive(true);
            }
            else
            {
                ammo.gameObject.SetActive(true);
                reloadArrow.SetActive(false);
            }
        }
    }

    public void OnChancgeAmmo(float currentAmmo, float allAmmo)
    {
        ammo.text = currentAmmo.ToString() + "/" + allAmmo.ToString();
    }
}
