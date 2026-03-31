using UnityEngine;

public class PcController : MonoBehaviour
{
    private Movement movement;

    private Player _player;
    public Player player
    {
        get
        {
            if (_player == null)
            {
                _player = FindObjectOfType<Player>();
                if (_player != null)
                    movement = _player.GetComponent<Movement>();
            }

            return _player;
        }
    }

    private LureShop _lureShop;
    public LureShop lureShop
    {
        get
        {
            if(_lureShop != null)
                return _lureShop;

            _lureShop = FindObjectOfType<LureShop>();
            return _lureShop;
        }
    }

    private void Update()
    {
        if (player == null)
            return;

        shootControl();
        lureBuy();

        var velocity = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            velocity += transform.forward;
        if (Input.GetKey(KeyCode.S))
            velocity -= transform.forward;

        if (Input.GetKey(KeyCode.D))
            velocity += transform.right;
        if (Input.GetKey(KeyCode.A))
            velocity -= transform.right;

        if (velocity.sqrMagnitude < 0)
            return;

        velocity.Normalize();

        movement.targetPos = movement.transform.position + velocity;
    }

    private void lureBuy()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (lureShop == null)
                return;

            lureShop.Buy(player);
        }
    }

    private void shootControl()
    {
        if (player.weapon.isAutomatic)
        {
            if (Input.GetButton("Fire1"))
            {
                player.weapon.Shoot();
            }
        }
        else
        {
            if (Input.GetButtonDown("Fire1"))
            {
                player.weapon.Shoot();
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            player.weapon.Reload();
        }
    }
}
