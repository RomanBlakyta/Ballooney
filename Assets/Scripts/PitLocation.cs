using UnityEngine;


public class PitLocation : BaseLocation
{
    private void Start()
    {
        isKnown = false;
        isSafe = false;
        name = "Pit";
        GameManager.Instance.OnPostRound += GameManager_OnPostRound;
    }

    private void Update()
    {
        DestroyCharacters();
    }

    private void GameManager_OnPostRound(object sender, System.EventArgs e)
    {
        if (!isKnown)
        {
            ObserveLocation();
            OpenLocation();
        }
    }

    private void DestroyCharacters()
    {
        if (isKnown && CountOfCharacters(this) != 0)
        {
            for (int i = 0; i < characterList.Count; i++)
            {
                if (characterList[i] != null)
                {
                    characterList[i].SelfDestroy(characterList[i]);
                    characterList[i] = null;
                }
            }
        }
    }

    private void ActivateLocation()
    {
        
    }
}
