using UnityEngine;

[CreateAssetMenu(fileName = "Valve Puzzle", menuName = "New Valve Puzzle")]
public class ValvePuzzle : ScriptableObject
{
    [SerializeField] private GameObject[] PlaceLocations;
    private int valveAmount;

    private void Awake()
    {
        valveAmount = PlaceLocations.Length;
    }


}
