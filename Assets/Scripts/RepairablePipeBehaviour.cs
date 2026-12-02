using System.Linq;
using UnityEngine;

public class RepairablePipeBehaviour : MonoBehaviour, Interaction
{

    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration;
    [SerializeField] private Inventory PlayerInventory;
    [SerializeField] private Material Toggled_Material;
    [SerializeField] private Canvas PuzzleUi;
    [SerializeField] PipePuzzle AssociatedPuzzle;

    private Renderer Object_Rederer;
    private PipeRepairPuzzle PuzzleScript;

    private void Awake()
    {
        Object_Rederer = GetComponent<Renderer>();
        PuzzleScript = PuzzleUi.GetComponent<PipeRepairPuzzle>();
    }
    public void Interact()
    {
        string[] inventory = PlayerInventory.GetInventory();
        if(inventory.Contains<string>("Repair Kit"))
        {

            
            PuzzleScript.enabled = true;
            PuzzleScript.GetPipeBehaviour(this);
            tag = "Untagged";

        } else
        {
            Debug.Log("Battlepass");
        }

        
    }

    public void FinishedPuzzle(bool puzzleDone)
    {
        if(puzzleDone == false)
        {
            tag = "Interactible";
            // Damage Player if has more than 2 lives
        } else
        {
            string[] inventory = PlayerInventory.GetInventory();
            Object_Rederer.material = Toggled_Material;
            PlayerInventory.RemoveItem(System.Array.IndexOf(inventory, "Repair Kit"));
            AssociatedPuzzle.FixPipe();
        }
        PuzzleScript.enabled = false;
        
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
