using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
using UnityEngine.AI;

public class GhostEventHandler : MonoBehaviour
{
    public static GhostEventHandler Instance { get; private set; }

    [Header("Sounds")]
    [SerializeField] private GameObject PlayerObject;
    [SerializeField] private AudioSource SFXPlayer;
    [SerializeField] private AudioClip[] WhisperSFXs;

    [Header("Ghost Stuff")]
    [SerializeField] private GameObject Ghost;
    [SerializeField] private GameObject GhostOrb;
    [SerializeField] private Material GhostMaterial;
    [SerializeField] private GameObject GhostHitBox;
    [SerializeField] private float GhostSpeed = 5f;
    [SerializeField] private float MaxGhostTime = 20f;
    [SerializeField] private float GhostDissolveTime = .8f;
    [SerializeField] private int MaxEventsSinceHaunt = 3;

    private CapsuleCollider GhostCollider;
    private NavMeshAgent GhostNavMesh;

    private bool AbortHaunt = false;
    private bool HasAttachment = false;

    private GhostHandler GHInstance;
    private PlayerRadius PRadius;

    private int Max_Events = 4;
    private int SinceHaunt = 0;

    private void Awake()
    {
        if (GhostEventHandler.Instance != null)
        {
            Destroy(this);
            return;
        }

        GhostEventHandler.Instance = this;

        GhostCollider = Ghost.GetComponent<CapsuleCollider>();
        GhostNavMesh = Ghost.GetComponent<NavMeshAgent>();
    }

    IEnumerator FadeIn()
    {
        float Step = 2;

        while (Step > .04)
        {
            Step -= (GhostDissolveTime * Time.fixedDeltaTime);
            GhostMaterial.SetFloat("_Offset", Step);
            yield return new WaitForFixedUpdate();
        }

        GhostMaterial.SetFloat("_Offset", .04f);
        GhostHitBox.SetActive(true);
        GhostNavMesh.speed = GhostSpeed;
        GhostCollider.enabled = true;
    }

    IEnumerator FadeOut()
    {
        float Step = .04f;

        GhostCollider.enabled = false;
        GhostNavMesh.speed = 0f;

        while (Step < 2)
        {
            Step += (GhostDissolveTime * Time.fixedDeltaTime);
            GhostMaterial.SetFloat("_Offset", Step);
            yield return new WaitForFixedUpdate();
        }

        GhostMaterial.SetFloat("_Offset", 2);

        if (HasAttachment)
        {
            //GhostOrb.transform.position = GHInstance.GetCurrentRoom().transform.position;
            GhostOrb.SetActive(true);
        }

        Ghost.SetActive(false);
        GHInstance.EndEvent();
    }

    IEnumerator Haunt()
    {
        float OutFor = 0;

        while (OutFor < MaxGhostTime)
        {
            if (AbortHaunt)
            {
                AbortHaunt = false;
                break;
            }

            OutFor += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        GhostHitBox.SetActive(false);
        StartCoroutine(FadeOut());

    }
    private void SpawnGhost()
    {
        if (HasAttachment)
        {
            Ghost.transform.position = GhostOrb.transform.position;
            GhostOrb.SetActive(false);
        }

        GHInstance.OnHauntStart();

        SinceHaunt = 0;

        GhostNavMesh.speed = 0f;
        GhostCollider.enabled = false;

        GhostMaterial.SetFloat("_Offset", 2);
        Ghost.SetActive(true);
        GhostHitBox.SetActive(false);

        StartCoroutine(FadeIn());
        StartCoroutine(Haunt());
    }

    public void PassiveDoors()
    {
        List<DoorInterface> DoorList = PRadius.GetDoorsInRadius();

        foreach (var item in DoorList)
        {
            item.ForceInteract(false);
        }
    }

    private void ShutDoors()
    {
        SinceHaunt++;

        List<DoorInterface> DoorList = PRadius.GetDoorsInRadius();

        foreach (var item in DoorList)
        {
            item.ForceInteract(false);
        }

        GHInstance.EndEvent();
    }

    private void PlayerSoundEvent(AudioClip Clip)
    {
        SinceHaunt++;
        AudioSource localSource = Instantiate(SFXPlayer);
        localSource.transform.position = PlayerObject.transform.position;
        localSource.gameObject.transform.SetParent(PlayerObject.transform);

        localSource.PlayOneShot(Clip);

        Destroy(localSource.gameObject, Clip.length);
        GHInstance.EndEvent();
    }

    private void LightFlickerEvent()
    {
        SinceHaunt++;
        // Need lights.
        GHInstance.EndEvent();
    }

    public void EndHaunt()
    {
        Debug.Log("End early");
        AbortHaunt = true;
    }

    public void RandomEvent()
    {
        if (SinceHaunt >= MaxEventsSinceHaunt)
        {
            SpawnGhost();
            return;
        }

        float chance = Random.Range(1, Max_Events);

        Debug.Log(chance);
        Debug.Log(Max_Events);

        chance = Mathf.Round(chance);

        if (chance == 1)
        {
            SpawnGhost();
        }
        else if (chance == 2)
        {
            ShutDoors();
        }
        else if(chance == 3)
        {
            int SoundChance = Random.Range(1, WhisperSFXs.Length);

            AudioClip WhisperSFX = WhisperSFXs[SoundChance];

            PlayerSoundEvent(WhisperSFX);
        } 
        else if(chance == 4)
        {
            LightFlickerEvent();
        }
    }

    private void Start()
    {
        GHInstance = GhostHandler.Instance;
        PRadius = PlayerRadius.Instance;
        HasAttachment = GHInstance.GetAttachment();
    }
}
