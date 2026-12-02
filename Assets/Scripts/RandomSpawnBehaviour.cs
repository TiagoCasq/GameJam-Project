using NUnit.Framework;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;

public class RandomSpawnBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject[] SpawnableItems;
    private List<GameObject> Spawnables;
    [SerializeField] private SpawnLimits ItemSpawnLimits;

    private int ChosenIndex;
    private GameObject ChosenObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Spawnables = SpawnableItems.ToList();

        ChosenIndex = Random.Range(0, SpawnableItems.Length-1);

        ChosenObject = SpawnableItems[ChosenIndex];

        ItemSpawnLimits.IsSpawnable(ChosenObject, this);

    }

    public void TakeDecision(bool feedback)
    {
        if (feedback == true)
        {

            Instantiate(ChosenObject, transform.position, transform.rotation);

        }
        else
        {
            Spawnables.Remove(ChosenObject);

            if (Spawnables != null && Spawnables.Count > 0)
            {
                ChosenIndex = Random.Range(0, Spawnables.Count - 1);

                ChosenObject = Spawnables[ChosenIndex];

                ItemSpawnLimits.IsSpawnable(ChosenObject, this);
            }

        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
