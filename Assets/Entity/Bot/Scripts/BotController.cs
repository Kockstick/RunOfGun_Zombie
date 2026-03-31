using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotController : MonoBehaviour
{
    private Bot bot;

    private void Awake()
    {
        bot = GetComponent<Bot>();
    }

    private void Update()
    {

    }
}
