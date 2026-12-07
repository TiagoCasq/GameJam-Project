using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mediumtable : MonoBehaviour, Interaction
{
    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration;

    [SerializeField] private Clues BodyClues;

    private InteractUI InteractionManager;
    private MediumUI UiMedium;

    private void Start()
    {
        InteractionManager = InteractUI.InteractionManager;
        UiMedium = MediumUI.Instance;
    }
    public void Interact()
    {
        Debug.Log("Interact");
        if(BodyClues.GetClues().Count > 0)
        {

            Dictionary<int, string[]> Clues = BodyClues.GetClues();
            string ChosenClue = Clues[0][0];

            BodyClues.RemoveClue(ChosenClue);

            UiMedium.Session();
        } else
        {
            InteractionManager.Warn("You haven't found any body clues :(");
        }
        
    }
    public string GetText() {
        return Object_Text;
    }

    public float GetDuration()
    {
        return Hold_Duration;
    }
}
