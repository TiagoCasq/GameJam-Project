using UnityEngine;

[CreateAssetMenu(fileName = "NewGhost", menuName ="Ghost Attributes")]

public class GhostSO : ScriptableObject
{
    [SerializeField] private string[] Attributes = new string[4];

    public string[] GetAttributes()
    {
        return Attributes;
    }
}
