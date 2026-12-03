using UnityEngine;

[CreateAssetMenu(fileName = "NewGhostClue", menuName = "Ghost Clue")]

public class GhostClueSO : ScriptableObject
{
    [SerializeField] private GameObject[] Presets = new GameObject[0];

    public GameObject[] GetPresets()
    {
        return Presets;
    }
}
