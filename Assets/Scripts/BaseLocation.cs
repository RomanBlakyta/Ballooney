using UnityEngine;
using System.Collections.Generic;
using System;

public abstract class BaseLocation : MonoBehaviour
{
    public event EventHandler OnOpeningLocation;

    [SerializeField] private List<Transform> spawnList;
    [SerializeField] protected List<Character> characterList;

    protected bool isKnown;
    protected bool isSafe;
    protected string name;

    private int countOfCharacters;

    private void Start()
    {
        GameManager.Instance.OnPostRound += GameManager_OnPostRound;
        GameManager.Instance.OnPreRound += GameManager_OnPreRound;
    }

    private void GameManager_OnPreRound(object sender, System.EventArgs e)
    {
        
    }

    private void GameManager_OnPostRound(object sender, System.EventArgs e)
    {
        OpenLocation();
    }

    public void CharacterSpawned(Character character)
    {
        int characterIndex = character.GetCurrentLocation().characterList.IndexOf(character);
        character.GetCurrentLocation().characterList[characterIndex] = null;

        for (int i = 0; i < 5; i++)
        {
            if (characterList[i] == null)
            {
                characterList[i] = character;
                character.transform.position = spawnList[i].position;
                i = 0;
                break;
            }
        }
    }

    protected int CountOfCharacters(BaseLocation location)
    {
        countOfCharacters = 0;
        foreach (Character character in location.characterList)
        {
            if (character != null)
            countOfCharacters++;
        }
        return countOfCharacters;
    }

    protected Character GetCharacter(BaseLocation location)
    {
        foreach (Character character in location.characterList)
        {
            if (character != null)
            return character;
        }
        return null;
    }

    private void OnMouseDown()
    {
        Cinemachine.Instance.FocusCameraOnLocation(this);
    }

    protected virtual void ObserveLocation()
    {
        if (CountOfCharacters(this) == 1)
        {
            if (isSafe)
            {
                Debug.Log("This is safe location");
                GetCharacter(this).ChangeObserveCloud(true);
            }
            else
            {
                Debug.Log("This is dangerous location");
                GetCharacter(this).ChangeObserveCloud(false);
            }
        }
    }

    public virtual void OpenLocation()
    {
        if (CountOfCharacters(this) >= 2)
        {
            isKnown = true;
            OnOpeningLocation?.Invoke(this, EventArgs.Empty);
        }
    }

}
