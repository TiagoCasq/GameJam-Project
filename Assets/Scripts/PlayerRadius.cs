using System.Collections.Generic;
using UnityEngine;

public class PlayerRadius : MonoBehaviour
{
    public static PlayerRadius Instance;

    private List<DoorInterface> DoorList = new List<DoorInterface>();

    private void Awake()
    {
        if (PlayerRadius.Instance)
        {
            Destroy(this);
            return;
        }

        PlayerRadius.Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public List<DoorInterface> GetDoorsInRadius()
    {
        return DoorList;
    }

    private void OnTriggerEnter(Collider other)
    {
        DoorInterface Handler = other.transform.GetComponentInParent<DoorInterface>();

        if (Handler == null)
        {
            return;
        }

        DoorList.Add(Handler);
    }

    private void OnTriggerStay(Collider other)
    {
        DoorInterface Handler = other.transform.GetComponentInParent<DoorInterface>();

        if (Handler == null || DoorList.Contains(Handler))
        {
            return;
        }

        DoorList.Add(Handler);
    }

    private void OnTriggerExit(Collider other)
    {
        DoorInterface Handler = other.transform.GetComponentInParent<DoorInterface>();

        if (Handler == null)
        {
            return;
        }

        if (DoorList.Contains(Handler))
        {
            DoorList.Remove(Handler);
        }
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
