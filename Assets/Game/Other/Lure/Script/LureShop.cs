using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LureShop : MonoBehaviour
{
    [SerializeField] private Lure prefab;
    [SerializeField] private int price = 5;

    public bool Buy(Player player)
    {
        if (player.coins < price)
            return false;

        player.coins -= price;
        SpavnLure(player.transform);
        return true;
    }

    private void SpavnLure(Transform player)
    {
        Vector3 pos = player.forward * 3 + player.position;
        pos.y = 0;
        Instantiate(prefab.gameObject, pos, Quaternion.identity);
    }
}
