using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = FindObjectOfType<Player>();
        AddCoin();
    }

    private void AddCoin()
    {
        player.coins++;
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }
}
