using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    private TextMeshProUGUI coinsTMP;

    public int coins
    {
        set
        {
            coinsTMP.text = value.ToString();
        }
    }

    private void Awake()
    {
        coinsTMP = GetComponent<TextMeshProUGUI>();
    }
}
