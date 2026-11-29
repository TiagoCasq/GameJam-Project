using System.Linq;
using UnityEngine;

public class RepairablePipeBehaviour : MonoBehaviour, Interaction
{

    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration;
    [SerializeField] private Inventory PlayerInventory;
    [SerializeField] private Material Toggled_Material;

    private Renderer Object_Rederer;

    private void Awake()
    {
        Object_Rederer = GetComponent<Renderer>();
    }
    public void Interact()
    {
        string[] inventory = PlayerInventory.GetInventory();
        if(inventory.Contains<string>("Repair Kit"))
        {

            Object_Rederer.material = Toggled_Material;
            PlayerInventory.RemoveItem(System.Array.IndexOf(inventory, "Repair Kit"));
            tag = "Untagged";

        } else
        {
            Debug.Log("Battlepass");
        }

        
    }

    public string GetText()
    {
        return Object_Text;
    }

    public float GetDuration()
    {
        return Hold_Duration;
    }
}
