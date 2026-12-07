using System.Linq;
using UnityEngine;

public class RepairablePipeBehaviour : MonoBehaviour, Interaction
{

    [SerializeField] private AudioSource SFXPlayer;
    [SerializeField] private AudioClip Repaired;

    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration;
    [SerializeField] private Inventory PlayerInventory;
    [SerializeField] private Material Toggled_Material;
    [SerializeField] private Canvas PuzzleUi;
    [SerializeField] PipePuzzle AssociatedPuzzle;

    private Renderer Object_Rederer;
    private PipeRepairPuzzle PuzzleScript;

    private InteractUI InteractionManager;

    private void Start()
    {
        InteractionManager = InteractUI.InteractionManager;
    }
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

            PuzzleUi.enabled = true;
            PuzzleScript.enabled = true;
            PuzzleScript.GetPipeBehaviour(this);
            tag = "Untagged";

        } else
        {
            InteractionManager.Warn("You dont have a repair kit on you");
        }

        
    }

    public void FinishedPuzzle(bool puzzleDone)
    {
        if(puzzleDone == false)
        {
            tag = "Interactible";
            
        } else
        {
            PlaySound(Repaired);
            string[] inventory = PlayerInventory.GetInventory();
            Object_Rederer.material = Toggled_Material;
            PlayerInventory.RemoveItem(System.Array.IndexOf(inventory, "Repair Kit"));
            AssociatedPuzzle.FixPipe();
        }
        PuzzleUi.GetComponent<Canvas>().enabled = false;
        PuzzleScript.enabled = false;
        
    }

    private void PlaySound(AudioClip Clip)
    {

        AudioSource localSource = Instantiate(SFXPlayer);
        localSource.transform.position = gameObject.transform.position;

        localSource.PlayOneShot(Clip);

        Destroy(localSource.gameObject, Clip.length);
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
