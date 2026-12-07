using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mediumtable : MonoBehaviour, Interaction
{
    [SerializeField] private string Object_Text;
    [SerializeField] private float Hold_Duration;

    [SerializeField] private Clues BodyClues;
    [SerializeField] private GameObject PlayerObject;
    [SerializeField] private GameObject TargetPosition;

    private InteractUI InteractionManager;
    private Vector3 InitialPosition;

    private float AnimDurationPlaceHolder = 3;

    private void Start()
    {
        InteractionManager = InteractUI.InteractionManager;
    }
    public void Interact()
    {
        Debug.Log("Interact");
        if(BodyClues.GetClues().Count > 0)
        {

            Dictionary<int, string[]> Clues = BodyClues.GetClues();
            string ChosenClue = Clues[0][0];

            BodyClues.RemoveClue(ChosenClue);

            Debug.Log(ChosenClue);

            InitialPosition = PlayerObject.transform.position;
            PlayerObject.transform.position = TargetPosition.transform.position;

            StartCoroutine(AnimationWait(AnimDurationPlaceHolder));

        } else
        {
            InteractionManager.Warn("You haven't found any body clues :(");
        }
        
    }

    private IEnumerator AnimationWait(float AnimationDuration)
    {
        float timer = 0f;
        while (timer < AnimationDuration)
        {
            Debug.Log("Step");
            timer += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        Debug.Log("End");

        PlayerObject.transform.position = InitialPosition;

    }

    public string GetText() {
        return Object_Text;
    }

    public float GetDuration()
    {
        return Hold_Duration;
    }
}
