using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public event EventHandler OnPreRound;
    public event EventHandler OnPostRound;

    public static GameManager Instance { get; private set; }

    private int day;
    private State state;
    private enum State
    {
        PreRound,
        PostRound,
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        RoundUI.Instance.OnNextButton += RoundUI_OnNextButton;
    }

    private void RoundUI_OnNextButton(object sender, EventArgs e)
    {
        state = State.PostRound;
        OnPostRound?.Invoke(this, EventArgs.Empty);
        day++;
    }

    /*
    private void Update()
    {
        switch (state)
        {
            case (State.PreRound):
                OnPreRound?.Invoke(this, EventArgs.Empty);
                break;
            case (State.PostRound):
                //Debug.Log("postRound");
                
                break;
        }
    }
    */

    public int GetDay()
    {
        return day;
    }
}
