using System.Collections.Generic;
using UnityEngine;

public class ClueSpawner : MonoBehaviour, GhostClueSpawn
{
    [SerializeField]private List<string> Presets = new List<string>();
    [SerializeField] private List<GhostClueSO> Assets = new List<GhostClueSO>();
    private GhostHandler instance;
    public void Spawn(string ToSpawn)
    {
        Debug.Log("Spawn");
        if (Presets.Contains(ToSpawn))
        {
            GameObject[] Pool = Assets[Presets.IndexOf(ToSpawn)].GetPresets();

            GameObject NewClue = Pool[0];

            Instantiate(NewClue, transform.position, Quaternion.identity);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(GhostHandler.Instance);

        if (GhostHandler.Instance == null)
        {
            //Destroy(this);
            return;
        }

        instance = GhostHandler.Instance;
        instance.AddClue(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
