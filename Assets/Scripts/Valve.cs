using UnityEngine;

public class Valve : MonoBehaviour, Interaction
{

    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration = 0f;
    [SerializeField] private ValvePuzzle AssociatedPuzzle;

    [SerializeField] private bool turned = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Interact()
    {
        turned = !turned;
        AssociatedPuzzle.TurnValve(turned);

    }

    public string GetText()
    {
        return Object_Text;
    }

    public float GetDuration()
    {
        return Hold_Duration;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
