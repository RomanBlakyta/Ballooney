using UnityEngine;

public class ForestLocation : BaseLocation
{
    private void Start()
    {
        isKnown = false;
        isSafe = true;
        name = "Forest";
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
        //activates if min 1 player standing in post pase
        if (CountOfCharacters(this) >= 1)
        {
                Resources.Instance.AddWood(CountOfCharacters(this));
                Debug.Log(Resources.Instance.GetWood());     
        }
    }
}
