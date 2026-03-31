using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;
using static UnityEngine.Rendering.DebugUI;

public class BotTargetManager : MonoBehaviour
{
    private Bot _bot;
    public Bot bot
    {
        get
        {
            return _bot;
        }
        set
        {
            _bot = value;
            bot.targetManager = this;
        }
    }

    private Movement movement;
    private Rotation rotation;

    private List<Entity> entities = new List<Entity>();

    private Entity _target;
    public Entity target 
    {
        get
        {
            if (_target == null)
                _target = FindObjectOfType<Player>();
            return _target;
        }
        private set
        {
            _target = value;
        }
    }

    private float timeUpdate = 0.5f;
    private float lastUpdate = 0;

    private void Awake()
    {
        bot = transform.parent.GetComponent<Bot>();
        movement = bot.GetComponent<Movement>();
        rotation = bot.GetComponent<Rotation>();
    }

    private void FixedUpdate()
    {
        if(Time.time - lastUpdate > timeUpdate)
            SlowUpdate();

        if (target == null)
        {
            var pos = new Vector3(Random.Range(-20, 20), 0, Random.Range(-20, 20));

            movement.targetPos = pos;
            return;
        }

        movement.targetPos = target.transform.position;
        rotation.SetTargetPos(target.transform.position);
    }

    private void SlowUpdate()
    {
        lastUpdate = Time.time;
        updateTarget();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.parent == null)
            return;
        if (!other.transform.parent.TryGetComponent(out Entity entity))
            return;
        if (entity as Bot != null)
            return;
        if (entities.Contains(entity))
            return;

        entities.Add(entity);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.parent == null)
            return;
        if (!other.transform.parent.TryGetComponent(out Entity entity))
            return;
        if (entity as Bot != null)
            return;
        if (!entities.Contains(entity))
            return;

        entities.Remove(entity);
    }

    public void updateTarget()
    {
        float distance = float.MaxValue;
        Entity enemy = null;

        for (int i = 0; i < entities.Count; i++)
        {
            var e = entities[i];
            if(e == null)
            {
                entities.RemoveAt(i--);
                continue;
            }

            float dist = Vector3.Distance(transform.position, e.transform.position);

            if (dist > distance)
                continue;

            distance = dist;
            enemy = e;
        }
        target = enemy;
    }
}
