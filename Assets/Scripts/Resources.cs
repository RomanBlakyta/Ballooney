using UnityEngine;

public class Resources : MonoBehaviour
{
    public static Resources Instance { get; private set; }
    private int wood;

    private void Awake()
    {
        Instance = this;
    }

    public int GetWood()
    {
        return wood;
    }

    public void AddWood(int newWood)
    {
        wood += newWood;
    }

    public int DistractAllWood()
    {
        int leftWood = wood;
        wood = 0;
        return leftWood;
    }
}
