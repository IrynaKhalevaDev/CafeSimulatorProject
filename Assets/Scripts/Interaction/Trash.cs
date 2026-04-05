using UnityEngine;

public class Trash : MonoBehaviour
{
    public enum TrashType
    {
        Organic,
        Plastic,
        Paper
    }

    public TrashType type;
}
