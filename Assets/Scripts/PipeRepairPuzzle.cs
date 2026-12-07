using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PipeRepairPuzzle : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI PressKey;
    [SerializeField] TextMeshProUGUI PressFeedback;
    [SerializeField] TextMeshProUGUI TimerTXT;
    [SerializeField] float InitialTimerValue;
    [SerializeField] Camera Cam;

    private float PuzzleTimer;


    private string[] PossibleKeyPresses = {"R", "F", "T", "G", "Y", "H", "K"};
    private string[] LeaveKeys = { "A", "W", "S", "D", "Esc" };
    private string ChosenKey;
    private string PressedKey = null;
    private int correct = 0;
    private int tries = 0;

    private RepairablePipeBehaviour PipeBehaviour;

    private bool Passed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        

    }

    private void OnEnable()
    {
        Passed = false;
        correct = 0;
        tries = 0;
        PressedKey = null;

        PuzzleTimer = InitialTimerValue+1;

        Cam.GetComponent<PlayerCameraControl>().enabled = false;

        ChosenKey = PossibleKeyPresses[Random.Range(0, PossibleKeyPresses.Length)];
        PressKey.text = ChosenKey;
        StartCoroutine(PuzzleSequence());
    }

    private void OnDisable()
    {
        Cam.GetComponent<PlayerCameraControl>().enabled = true;
    }

    public void GetPipeBehaviour(RepairablePipeBehaviour Behaviour)
    {
        PipeBehaviour = Behaviour;
    }

    private IEnumerator QuickFeedback(bool correct)
    {
        double miniTimer = 0.5;
        if (correct)
        {

            PressFeedback.text = "Nice!";

            while(miniTimer > 0)
            {
                miniTimer -= Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }

            PressFeedback.text = "";
        }
        else
        {

            PressFeedback.text = "Wrong...";

            while (miniTimer > 0)
            {
                miniTimer -= Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }

            PressFeedback.text = "";

        }
    }

    private IEnumerator PuzzleSequence()
    {
        while (correct < 5)
        {

            InputSystem.onAnyButtonPress.CallOnce(key => PressedKey = key.displayName);
            if(LeaveKeys.Contains<string>(PressedKey))
            {
                Passed = false;
                break;
            }

            if (PossibleKeyPresses.Contains<string>(PressedKey))
            {
                if (PressedKey == ChosenKey)
                {
                    
                    correct++;
                    StopCoroutine("QuickFeedback");
                    StartCoroutine(QuickFeedback(true));

                    PuzzleTimer = InitialTimerValue+1;
                    TimerTXT.text = "" + (int)PuzzleTimer + "...";
                    Passed = true;

                }
                else
                {
                    
                    tries++;
                    StopCoroutine("QuickFeedback");
                    StartCoroutine(QuickFeedback(false));

                    PuzzleTimer = InitialTimerValue+1;
                    TimerTXT.text = "" + (int)PuzzleTimer + "...";
                    correct = 0;
                    if(tries >= 3)
                    {
                        Passed = false;
                        break;
                    }

                }

                ChosenKey = PossibleKeyPresses[Random.Range(0, PossibleKeyPresses.Length)];
                PressedKey = null;
                PressKey.text = ChosenKey;
            }

            if(PuzzleTimer <= 0)
            {
                Passed = false;
                break;
            }

            PuzzleTimer -= Time.deltaTime;
            TimerTXT.text = "" + (int)PuzzleTimer + "...";

            yield return new WaitForEndOfFrame();
        
        }

        PipeBehaviour.FinishedPuzzle(Passed);
        PressKey.text = null;

        Debug.Log("Finished Puzzle on: " + Passed);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
