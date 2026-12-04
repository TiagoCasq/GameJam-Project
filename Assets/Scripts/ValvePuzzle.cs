using UnityEngine;


public class ValvePuzzle : MonoBehaviour
{

    [SerializeField] private int valveAmountForTarget;
    [SerializeField] private bool targetReached = false;
    [SerializeField ]private int valveTurnedAmount;

    [SerializeField] private bool puzzleEnabled = false;

    public void TurnValve(bool TurnState)
    {
        
        if (TurnState)
        {
            valveTurnedAmount++;
        } else
        {
            valveTurnedAmount--;
        }
        CheckTurnedValves();
    }

    public void CheckTurnedValves()
    {
        if(puzzleEnabled == true)
        {

            if (valveTurnedAmount == valveAmountForTarget && !targetReached)
            {
                targetReached = true;


                Debug.Log("Did something");

            }
            else if (valveTurnedAmount < valveAmountForTarget && targetReached || valveTurnedAmount > valveAmountForTarget && targetReached)
            {
                targetReached = false;


                Debug.Log("Undid something");

            }

        }
        
    }

    public void ActivatePuzzle()
    {
        puzzleEnabled = true;
        CheckTurnedValves();
    }

    public bool CheckCondition()
    {
        return targetReached;
    }

}
