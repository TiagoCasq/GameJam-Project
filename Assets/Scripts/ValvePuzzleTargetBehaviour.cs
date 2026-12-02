using System;
using Unity.VisualScripting;
using UnityEngine;

public class ValvePuzzleTargetBehaviour : MonoBehaviour
{
    [SerializeField] private ValvePuzzle AssociatedPuzzle;
    [SerializeField] private Material doneMat;
    [SerializeField] private Material undoneMat;

    private bool active = false;
    private bool activeCheck = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DoAction(active);
    }

    public void DoAction(bool state)
    {
        if (state)
        {
            this.GetComponent<Renderer>().material = doneMat;
        } else
        {
            this.GetComponent<Renderer>().material = undoneMat;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(AssociatedPuzzle != null)
        {
            active = AssociatedPuzzle.CheckCondition();
            if (active != activeCheck)
            {
                activeCheck = active;
                DoAction(active);
            }
        }
        
    }
}
