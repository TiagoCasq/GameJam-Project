using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections;
using System.Linq;
using Unity.Collections;
using UnityEngine;
using UnityEngine.AI;
using Unity.VisualScripting;

public class GhostHandler : MonoBehaviour
{
    private Dictionary<string, string[]> GhostTypes = new();

    [Header("Ghost Types")]
    [SerializeField] private List<string> GhostNames;
    [SerializeField] private List<GhostSO> GhostAttributes;

    [Header("Activity Types")]
    [SerializeField] private List<string> ActivityTypes = new();
    [SerializeField] private List<int> ActivityIntervals = new();
    [SerializeField] private List<string> ActivityDescriptions = new();

    [Header("Aggressiveness Types")]
    [SerializeField] private List<string> AggTypes = new();
    [ColorUsage(true, true)]
    [SerializeField] private List<Color> AggColor;
    [ColorUsage(true, true)][SerializeField] private Color DefaultColor;
    [SerializeField] private List<float> AggTimes;
    [SerializeField] private float LoseTime = 3f;
    [SerializeField] private List<string> AggDescription;

    [Header("Attachment Types")]
    private bool HasAttachment = false;
    private bool Attached = false;
    [SerializeField] private List<GameObject> Rooms = new();

    [Header("Ghost Data")]
    [SerializeField] private GameObject Ghost;
    [SerializeField] private GameObject GhostOrb;
    private NavMeshAgent OrbAgent;

    [Header("Other")]
    [SerializeField] private int MinClues = 3;
    [SerializeField] private int SpawnChance = 30;
    [SerializeField] private List<string> Spawnable;
    [SerializeField] private float BaseEventChance = 10f;
    [SerializeField] private float EventIncrement = 5f;
    [SerializeField] private float EventCheck = 10f;
    [SerializeField] private Material GhostMat;

    private GhostEventHandler EventHandler;
    private MainInput PlrInput;

    private List<GhostClueSpawn> AvailableSpawns = new();
    private Dictionary<string, int> Spawnable_Stats = new();

    private string CustomActivity = "null";
    private string CustomAgg = "null";
    private int EventCount = 0;
    private int SpawnedClues = 0;
    private string[] Ghost_Names;
    private string Current_Ghost = null;
    private bool EventActive = false;
    private float TimeSinceEvent = 0;
    private float CurrentEventChance;

    private GameObject CurrentRoom = null;

    private bool HeatReaction = false;
    private bool ColdReaction = false;

    private List<Transform> WalkablePositions = new();

    public static GhostHandler Instance { get; private set; }

    public float GetLoseTime()
    {
        return LoseTime;
    }

    public void OnHauntStart()
    {
        if (CustomAgg != null && AggTypes.Contains(CustomAgg))
        {
            PlrInput.WriteClue(CustomAgg, AggDescription[AggTypes.IndexOf(CustomAgg)], false, 1);
            CustomAgg = "null";
        }
    }

    public List<Transform> GetPositions()
    {
        return WalkablePositions;
    }

    public bool GetAttachment()
    {
        return HasAttachment;
    }

    public GameObject GetCurrentRoom()
    {
        return CurrentRoom;
    }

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

        OrbAgent = GhostOrb.GetComponent<NavMeshAgent>();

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
            else if (item == "Attached")
            {

                int chance = (Random.Range(1, Rooms.Count)) - 1;

                Debug.Log(chance);
                Debug.Log(Rooms[chance]);

                IList RoomPositions = Rooms[chance].GetComponent<IList>();

                if (RoomPositions == null)
                {
                    continue;
                }

                Debug.Log("Has IList");

                WalkablePositions = RoomPositions.GetGOs();
                GhostOrb.transform.position = Rooms[chance].GetComponent<Transform>().position;

                HasAttachment = true;
                Attached = true;

                CurrentRoom = Rooms[chance];

                OrbAgent.agentTypeID = NavMesh.GetSettingsByIndex(chance + 1).agentTypeID;
            }
            else if (item == "Roams")
            {
                HasAttachment = true;
                GhostOrb.SetActive(true);
            }

            if (AggTypes.Contains(item))
            {
                int AggIndex = AggTypes.IndexOf(item);

                var GoalColor = AggColor[AggIndex];

                GhostMat.SetColor("_Fresnel_Color", GoalColor);
                LoseTime = AggTimes[AggIndex];
                CustomAgg = item;

            }
            else
            {
                GhostMat.SetColor("_Fresnel_Color", DefaultColor);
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

        if (Pool.Count > 0)
        {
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
    } 

    void Start()
    {
        StartCoroutine(HandleSpawns());

        CurrentEventChance = BaseEventChance;
        EventHandler = GhostEventHandler.Instance;
        PlrInput = MainInput.InputHandler;

        if (Attached)
        {
            GhostOrb.SetActive(true);
        }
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
