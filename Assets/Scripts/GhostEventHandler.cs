using System.Collections;
using UnityEngine;

public class GhostEventHandler : MonoBehaviour
{
    public static GhostEventHandler Instance { get; private set; }

    [SerializeField] private GameObject Ghost;
    [SerializeField] private float MaxGhostTime = 20f;
    [SerializeField] private float GhostDissolveTime = .8f;

    private GhostHandler GHInstance;

    private int Max_Events = 1;
    private Material GhostMaterial;

    private void Awake()
    {
        if (GhostEventHandler.Instance != null)
        {
            Destroy(this);
            return;
        }

        GhostEventHandler.Instance = this;
        GhostMaterial = Ghost.GetComponent<Renderer>().material;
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
    }

    IEnumerator FadeOut()
    {
        float Step = .04f;

        while (Step < 2)
        {
            Step += (GhostDissolveTime * Time.fixedDeltaTime);
            GhostMaterial.SetFloat("_Offset", Step);
            yield return new WaitForFixedUpdate();
        }

        GhostMaterial.SetFloat("_Offset", 2);
        Ghost.SetActive(false);
        GHInstance.EndEvent();
    }

    IEnumerator Haunt()
    {
        float OutFor = 0;

        while (OutFor < MaxGhostTime)
        {
            OutFor += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        StartCoroutine(FadeOut());

    }
    private void SpawnGhost()
    {
        GhostMaterial.SetFloat("_Offset", 2);
        Ghost.SetActive(true);

        StartCoroutine(FadeIn());
        StartCoroutine(Haunt());
    }

    public void RandomEvent()
    {
        int chance = Random.Range(1, Max_Events);

        if (chance == 1)
        {
            SpawnGhost();
        }
    }

    private void Start()
    {
        GHInstance = GhostHandler.Instance;
    }
}
