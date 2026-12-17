using UnityEngine;

public class StartLocation : BaseLocation
{
    private void Start()
    {
        isKnown = false;
        isSafe = true;
        name = "Start";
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
