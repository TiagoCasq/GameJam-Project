using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class PipeRepairPuzzle : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI PressKey;
    [SerializeField] GameObject AssociatedPipe;

    private string[] PossibleKeyPresses = {"A", "W", "S", "D", "R", "F", "T", "Q", "G", "Y", "H", "K"};
    private string ChosenKey;
    private string PressedKey = "";
    private int correct = 0;

    private int tries = 0;

    private RepairablePipeBehaviour PipeBehaviour;

    private bool Passed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Passed = false;
        PipeBehaviour = AssociatedPipe.GetComponent<RepairablePipeBehaviour>();

    }

    private void OnEnable()
    {

        ChosenKey = PossibleKeyPresses[Random.Range(0, PossibleKeyPresses.Length)];
        PressKey.text = ChosenKey;
        PuzzleSequence();
    }

    private IEnumerator PuzzleSequence()
    {
        while (!Input.anyKeyDown)
        {

            InputSystem.onAnyButtonPress.CallOnce(key => PressedKey = key.displayName);
            yield return null;

        
        }

       
        if (PressedKey == ChosenKey)
        {
            correct++;
        }
        else
        {
            tries++;
        }
        PressedKey = "";
        ChosenKey = PossibleKeyPresses[Random.Range(0, PossibleKeyPresses.Length)];

        PressKey.text = ChosenKey;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
