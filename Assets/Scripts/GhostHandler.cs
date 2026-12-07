using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections;
using System.Linq;
using Unity.Collections;
using UnityEngine;

public class GhostHandler : MonoBehaviour
{
    private Dictionary<string, string[]> GhostTypes = new Dictionary<string, string[]>();

    [Header("Ghost Types")]
    [SerializeField] private List<string> GhostNames;
    [SerializeField] private List<GhostSO> GhostAttributes;

    [Header("Activity Types")]
    [SerializeField] private List<string> ActivityTypes = new List<string>();
    [SerializeField] private List<int> ActivityIntervals = new List<int>();
    [SerializeField] private List<string> ActivityDescriptions = new List<string>();

    [Header("Other")]
    [SerializeField] private int MinClues = 3;
    [SerializeField] private int SpawnChance = 30;
    [SerializeField] private List<string> Spawnable;
    [SerializeField] private float BaseEventChance = 10f;
    [SerializeField] private float EventIncrement = 5f;
    [SerializeField] private float EventCheck = 10f;

    private GhostEventHandler EventHandler;
    private MainInput PlrInput;

    private List<GhostClueSpawn> AvailableSpawns = new List<GhostClueSpawn>();
    private Dictionary<string, int> Spawnable_Stats = new Dictionary<string, int>();

    private string CustomActivity = "null";
    private int EventCount = 0;
    private int SpawnedClues = 0;
    private string[] Ghost_Names;
    private string Current_Ghost = null;
    private bool EventActive = false;
    private float TimeSinceEvent = 0;
    private float CurrentEventChance;

    private bool HeatReaction = false;
    private bool ColdReaction = false;

    public static GhostHandler Instance { get; private set; }

    public List<string> GetAllGhosts()
    {
        return Ghost_Names.ToList<string>();
    }

    public string GetGhost()
    {
        return Current_Ghost;
    }

    public string[] GetAttributes()
    {
        return GhostTypes[Current_Ghost];
    }

    public string[] GetSpecificAtrributes(string ChosenGhost)
    {
        return GhostTypes[ChosenGhost];
    }

    public int[] ClueStats()
    {
        int[] ToPass = new int[2];
        ToPass[0] = SpawnedClues;
        ToPass[1] = MinClues;
        return ToPass;
    }

    public void AddClue(GhostClueSpawn ToAdd)
    {
        AvailableSpawns.Add(ToAdd);
    }

    public void EndEvent()
    {
        EventActive = false;
    }

    public void TempReact(string temp)
    {
        if (temp == "Heat" && HeatReaction)
        {
            Debug.Log("Reacts to heat");
        }
        else if (temp == "Cold" && ColdReaction)
        {
            Debug.Log("Reacts to cold");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created\
    private void Awake()
    {
        if (GhostHandler.Instance != null)
        {
            Destroy(this);
            return;
        }

        GhostHandler.Instance = this;

        int NameIndex = 0;

        foreach(var item in GhostNames)
        {
            //Debug.Log(NameIndex);
            //Debug.Log(GhostAttributes[NameIndex]);
            //Debug.Log(GhostTypes);
            GhostTypes[item] = GhostAttributes[NameIndex].GetAttributes();
            NameIndex++;
        }

        Ghost_Names = new string[GhostTypes.Count];
        int index = 0;

        foreach (var item in GhostTypes)
        {
            Ghost_Names.SetValue(item.Key, index);
            index++;
        }

        int Chance = Random.Range(0, GhostTypes.Count);
        Current_Ghost = Ghost_Names.ElementAt(Chance);

        foreach (var item in GhostTypes[Current_Ghost])
        {
            if (Spawnable.Contains(item))
            {
                Spawnable_Stats[item] = 0;
            }
            else if (ActivityTypes.Contains(item))
            {
                Debug.Log("Contains " + item);
                CustomActivity = item;
                EventCheck = ActivityIntervals[ActivityTypes.IndexOf(item)];
            }
            else if (item == "Heat")
            {
                HeatReaction = true;
            }
            else if (item == "Cold")
            {
                ColdReaction = true;
            }
        }
        Debug.Log(Current_Ghost);

    }

    IEnumerator HandleSpawns()
    {
        Debug.Log("Waiting");

        float Preparation = 0;

        while (Preparation < 3)
        {
            Preparation += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        //Debug.Log("Proceed");

        List<string> Pool = new List<string>();

        foreach (var item in Spawnable_Stats)
        {
            Pool.Add(item.Key);
        }

        //Debug.Log(Pool);
        //Debug.Log(AvailableSpawns);

        for (int i = 0; i < AvailableSpawns.Count; i++)
        {
            string ToSpawn = Pool[Random.Range(0, Pool.Count)];

            if (AvailableSpawns.Count - i <= MinClues && SpawnedClues < MinClues)
            {
                foreach (var item in Spawnable_Stats)
                {
                    if (item.Value == 0)
                    {
                        ToSpawn = item.Key;
                        break;
                    }
                }

                AvailableSpawns[i].Spawn(ToSpawn);
                Spawnable_Stats[ToSpawn] += 1;
                SpawnedClues++;
                continue;
            }

            int Chance = Random.Range(0, 100);

            if (Chance <= SpawnChance)
            {
                AvailableSpawns[i].Spawn(ToSpawn);
                Spawnable_Stats[ToSpawn] += 1;
                SpawnedClues++;
            }
            yield return new WaitForEndOfFrame();
        }
    } 

    void Start()
    {
        StartCoroutine(HandleSpawns());

        CurrentEventChance = BaseEventChance;
        EventHandler = GhostEventHandler.Instance;
        PlrInput = MainInput.InputHandler;
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (EventHandler == null || EventActive)
        {
            return;
        }

        if (TimeSinceEvent >= EventCheck) 
        {
            float chance = Random.Range(0, 100);

            //Debug.Log("Chance: "+ CurrentEventChance);

            if (chance <= CurrentEventChance)
            {
                CurrentEventChance = BaseEventChance;
                EventActive = true;
                EventHandler.RandomEvent();
                EventCount++;

                if (EventCount > 2)
                {
                    if (CustomActivity == "null")
                    {
                        return;
                    }

                    PlrInput.WriteClue(CustomActivity, ActivityDescriptions[ActivityTypes.IndexOf(CustomActivity)], false, 1);
                    CustomActivity = "null";

                }
                //Debug.Log("Event");
            }
            else
            {
                CurrentEventChance += EventIncrement;
               //Debug.Log("Check Fail");
            }

            TimeSinceEvent = 0;
        }

        TimeSinceEvent += Time.fixedDeltaTime;
    }
}
