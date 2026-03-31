using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spavner : MonoBehaviour
{
    [SerializeField] private float spavnDistance = 10;
    public bool canSpavn
    {
        get
        {
            if(player == null)
                return false;

            if(Vector3.Distance(transform.position, player.transform.position) < spavnDistance)
                return false;

            return true;
        }
    }

    private Player _player;
    private Player player
    {
        get
        {
            if (_player != null)
                return _player;

            _player = FindObjectOfType<Player>();

            return _player;
        }
        set
        {
            _player = value;
        }
    }
}
