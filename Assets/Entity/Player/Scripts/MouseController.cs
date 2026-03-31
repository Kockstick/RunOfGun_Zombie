using UnityEngine;

public class MouseController : MonoBehaviour
{
    [SerializeField] private LayerMask layerMask;

    private Camera mainCamera;
    private Rotation rotation;

    private Player _player;
    public Player player
    {
        get
        {
            if (_player == null)
            {
                _player = FindObjectOfType<Player>();

                if (_player != null)
                    rotation = _player.GetComponent<Rotation>();
            }

            return _player;
        }
    }

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (player == null)
            return;

        rotation.SetTargetPos(GetPosition());
    }

    public Vector3 GetPosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask))
        {
            return hit.point;
        }

        return Vector3.zero;
    }
}
