using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    private AmmoUI ammoUI;
    private CoinUI coinUI;
    public Weapon weapon
    {
        set
        {
            ammoUI.weapon = value;
        }
    }

    [SerializeField] private TextMeshProUGUI tmpHealth;
    public int health
    {
        set
        {
            tmpHealth.text = value.ToString();
        }
    }

    public int coins
    {
        set
        {
            coinUI.coins = value;
        }
    }

    private void Awake()
    {
        ammoUI = FindObjectOfType<AmmoUI>();
        coinUI = FindObjectOfType<CoinUI>();
    }
}
