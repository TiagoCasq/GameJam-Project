using UnityEngine;

[CreateAssetMenu(fileName = "Valve Puzzle", menuName = "New Valve Puzzle")]
public class ValvePuzzle : ScriptableObject
{

    [SerializeField] private int valveAmountForTarget;
    [SerializeField] private bool targetReached = false;
    [SerializeField ]private int valveTurnedAmount;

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
        if (valveTurnedAmount == valveAmountForTarget && !targetReached)
        {
            targetReached = true;
            
           
            Debug.Log("Did something");

        }
        else if(valveTurnedAmount < valveAmountForTarget && targetReached || valveTurnedAmount > valveAmountForTarget && targetReached)
        {
            targetReached = false;
            
            
            Debug.Log("Undid something");

        }
        
    }

    public bool CheckCondition()
    {
        return targetReached;
    }

}
