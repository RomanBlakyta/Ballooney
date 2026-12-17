using UnityEngine;

public class MountainLocation : BaseLocation
{
    private void Start()
    {
        isKnown = false;
        isSafe = true;
        name = "Mountain";
        GameManager.Instance.OnPostRound += GameManager_OnPostRound;
    }

    private void GameManager_OnPostRound(object sender, System.EventArgs e)
    {
        if (!isKnown)
        {
            ObserveLocation();
            OpenLocation();
        }
        else
        {
            ActivateLocation();
        }
    }

    private void ActivateLocation()
    {
        int woodRequired = 10;
        if (CountOfCharacters(this) >= 1)
        {
            if (Resources.Instance.GetWood() >= woodRequired)
            {
                Resources.Instance.DistractAllWood();
                Debug.Log("You won!");
            }      
        }
    }
}
