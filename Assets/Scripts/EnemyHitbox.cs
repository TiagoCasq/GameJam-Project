using Unity.VisualScripting;
using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private PlayerStats PStats;
    [SerializeField] private Animator GhostAnimator;

    private GhostEventHandler GEventHandler;
    private MainInput PlrInput;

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

        var direction = (Hit.transform.position - transform.position);

        if (Physics.Raycast(transform.position, direction.normalized, out RaycastHit hit2, direction.magnitude))
        {
            Debug.Log(hit2);

            if (hit2.transform != Hit.transform)
            {
                return;
            }
        }

        if (Hit.CompareTag("Player"))
        {
            if (PStats != null)
            {
                PStats.TakeDamage();

                GhostAnimator.SetTrigger("Attack");

                if (GEventHandler != null)
                {
                    Debug.Log("Request end");
                    GEventHandler.EndHaunt();
                }

                if (PlrInput != null)
                {
                    PlrInput.Hit();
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
            PlrInput = MainInput.InputHandler;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
