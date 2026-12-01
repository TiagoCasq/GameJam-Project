using System;
using UnityEngine;

public class RandomSpawnBehaviour : MonoBehaviour
{
    [SerializeField] private GameObject[] SpawnableItems;
    [SerializeField] private SpawnLimits ItemSpawnLimits;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        for (int i = 0; i < SpawnableItems.Length; i++)
        {

            GameObject ChosenObject = SpawnableItems[i];

            bool Spawnable = ItemSpawnLimits.IsSpawnable(ChosenObject);

            if (Spawnable == true)
            {

                Instantiate(SpawnableItems[i], this.transform);
                return;

            }

        }

    }

    private void TakeDecision(bool feedback)
    {



    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
