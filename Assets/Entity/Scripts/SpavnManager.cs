using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpavnManager : MonoBehaviour
{
    [SerializeField] private List<Entity> botPrefabs;
    private static List<Entity> currentBots = new List<Entity>();

    public int wave = 0;
    [SerializeField] private float botsInWave = 1.5f;

    [SerializeField] private float deloy = 0.2f;

    [SerializeField] private float timeToNextWave = 3;
    private bool canSpavn = true;

    private List<Spavner> spavners;

    private void Awake()
    {
        spavners = FindObjectsByType<Spavner>(FindObjectsSortMode.None).ToList();
    }

    private void Update()
    {
        if (currentBots.Count > 0)
            return;

        if (canSpavn)
            StartCoroutine(Spavn());
    }

    private IEnumerator Spavn()
    {
        canSpavn = false;
        yield return new WaitForSeconds(timeToNextWave);

        wave++;

        while (currentBots.Count < System.Convert.ToInt32(wave * botsInWave))
        {
            yield return new WaitForSeconds(deloy);
            spavn(botPrefabs[Random.Range(0, botPrefabs.Count)]);
        }
        canSpavn = true;
    }

    public static void OnDie(Entity entity)
    {
        if(currentBots.Contains(entity))
            currentBots.Remove(entity);
    }

    private void spavn(Entity entity)
    {
        var obj = Instantiate(entity, getSpavner().transform.position, Quaternion.identity);
        Entity ent = obj.GetComponent<Entity>();
        currentBots.Add(ent);
    }

    private Spavner getSpavner()
    {
        var freeSpavners = spavners.Where(u => u.canSpavn).ToList();
        
        var res = freeSpavners[Random.Range(0, freeSpavners.Count)];

        if(res != null)
            return res;

        return null;
    }
}
