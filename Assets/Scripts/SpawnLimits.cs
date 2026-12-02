using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;


public class SpawnLimits : MonoBehaviour
{
    [SerializeField] private GameObject[] ItemPrefabs;
    [SerializeField] private int[] MaxSpawnable;

    private int[] AmountSpawned;
    private GameObject Item;

    private List<Dictionary<RandomSpawnBehaviour, GameObject>> SpawnRequests;
    private List<Dictionary<RandomSpawnBehaviour, GameObject>> SpawnRequestsBuffer;

    private RandomSpawnBehaviour ChosenScript;

    private void Awake()
    {

        AmountSpawned = new int[ItemPrefabs.Length];

        for (int i=0; i<AmountSpawned.Length; i++)
        {
            AmountSpawned[i] = 0;
        }

    }

    public IEnumerator Check(GameObject Item, RandomSpawnBehaviour AssociatedScript)
    {
        float timer = 0;

        float randomTimer = Random.Range(1, 10);

        //Debug.Log(randomTimer + " | " + AssociatedScript.gameObject.name);

        while (timer < randomTimer)
        {
            timer += 1;
            yield return new WaitForEndOfFrame();
        }

        if (ItemPrefabs.Contains<GameObject>(Item))
        {

            int index = System.Array.IndexOf(ItemPrefabs, Item);

            int currentSpawned = AmountSpawned[index];
            int MaxSpawns = MaxSpawnable[index];

            if (currentSpawned == MaxSpawns)
            {
                AssociatedScript.TakeDecision(false);
            }
            else
            {
                AmountSpawned[index]++;
                AssociatedScript.TakeDecision(true);
            }

        }
        else
        {
            AssociatedScript.TakeDecision(false);
        }

    }


    public void IsSpawnable(GameObject Item, RandomSpawnBehaviour AssociatedScript)
    {

        RandomSpawnBehaviour script = AssociatedScript;

        StartCoroutine(Check(Item, script));

    }

}
