using UnityEngine;
using UnityEngine.AI;

public class Movement : MonoBehaviour
{
    public NavMeshAgent agent { get; private set; }
    private Animator animator;

    private Vector3 _targetPos;
    public Vector3 targetPos
    {
        get
        {
            return _targetPos;
        }
        set
        {
            _targetPos = value;
            if (agent.isActiveAndEnabled)
                agent.SetDestination(targetPos);
        }
    }

    private bool _isMove;
    public bool isMove
    {
        get
        {
            return _isMove;
        }
        set
        {
            _isMove = value;
            animator.SetBool("isMove", value);
        }
    }

    private void Awake()
    {
        animator = GetComponent<Animator>();

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
    }

    private void Update()
    {
        if (agent.velocity != Vector3.zero)
        {
            if (!isMove)
                isMove = true;
        }
        else
        {
            if (isMove)
                isMove = false;
        }
    }

    public void SetSpeed(float speed)
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        agent.speed = speed;
    }
}
