using UnityEngine;

public class LawnLocation : BaseLocation
{
    private void Start()
    {
        isKnown = false;
        isSafe = true;
        name = "Lawn";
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
        
    }
}
