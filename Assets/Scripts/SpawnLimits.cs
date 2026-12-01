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

    private float timer;
    IEnumerator Wait()
    {
        timer = 0;

        while(timer < 2)
        {
            timer += Time.deltaTime;


            yield return new WaitForEndOfFrame();
        }

        

    }

    public void QueueSpawns(Dictionary<RandomSpawnBehaviour, GameObject> SpawnRequest)
    {

        SpawnRequests.Add(SpawnRequest);

        SpawnRequestsBuffer = SpawnRequests;

        StopCoroutine(Wait());
        StartCoroutine(Wait());

    }

    public bool IsSpawnable(GameObject Item)
    {

        

        if (ItemPrefabs.Contains<GameObject>(Item))
        {

            int index = System.Array.IndexOf(ItemPrefabs, Item);

            int currentSpawned = AmountSpawned[index];
            int MaxSpawns = MaxSpawnable[index];

            if (currentSpawned == MaxSpawns)
            {
                return false;
            }
            else
            {
                AmountSpawned[index]++;
                return true;
            }

        } else
        {
            return false;
        }
        

    }

}
