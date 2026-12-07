using System.Collections.Generic;
using UnityEngine;

public class RoomHandler : MonoBehaviour, IList
{
    [SerializeField] private List<Transform> Positions = new();
    public List<Transform> GetGOs()
    {
        return Positions;
    }
}
