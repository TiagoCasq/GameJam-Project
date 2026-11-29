using System;
using UnityEngine;

public class PipePuzzle : MonoBehaviour
{

    [SerializeField] private ValvePuzzle ValvePuzzle;
    [SerializeField] private int NeededPipes;

    private int FixedPipes = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void FixPipe()
    {
        FixedPipes++;

        if(FixedPipes >= NeededPipes)
        {
            ValvePuzzle.ActivatePuzzle();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
