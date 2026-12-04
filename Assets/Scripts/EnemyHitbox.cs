using Unity.VisualScripting;
using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private PlayerStats PStats;

    private GhostEventHandler GEventHandler;

    private void OnTriggerStay(Collider other)
    {
        GameObject Hit = other.gameObject;

        if (!Hit.CompareTag("Player")) {
            DoorInterface Handler = Hit.GetComponentInParent<DoorInterface>();

            if (Handler == null)
            {
                return;
            }

            Handler.ForceInteract(true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("hit");

        GameObject Hit = other.gameObject;

        if (Hit.CompareTag("Player"))
        {
            if (PStats != null)
            {
                PStats.TakeDamage();

                if (GEventHandler != null)
                {
                    Debug.Log("Request end");
                    GEventHandler.EndHaunt();
                }
            }
        }
        else
        {
            DoorInterface Handler = Hit.GetComponentInParent<DoorInterface>();

            if (Handler == null)
            {
                return;
            }

            Handler.ForceInteract(true);
        }
    }

    void Start()
    {
        if (GhostEventHandler.Instance != null)
        {
            GEventHandler = GhostEventHandler.Instance;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
