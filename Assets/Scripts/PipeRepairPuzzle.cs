using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PipeRepairPuzzle : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI PressKey;
    [SerializeField] Camera Cam;



    private string[] PossibleKeyPresses = {"R", "F", "T", "Q", "G", "Y", "H", "K"};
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
                    Debug.Log("Correct " + correct);

                    Passed = true;

                }
                else
                {
                    
                    tries++;
                    Debug.Log("Incorrect " + tries);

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
            
            yield return new WaitForEndOfFrame();
        
        }

        PipeBehaviour.FinishedPuzzle(Passed);
        PressKey.text = null;

        Debug.Log("Finished");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
