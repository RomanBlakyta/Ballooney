using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class RoundUI : MonoBehaviour
{
    public static RoundUI Instance { get; private set; }

    public event EventHandler OnNextButton;

    [SerializeField] private Button nextButton;
    [SerializeField] TextMeshProUGUI dayNumberText;
    [SerializeField] TextMeshProUGUI woodNumberText;

    private void Awake()
    {
        Instance = this;

        nextButton.onClick.AddListener(() =>
        {
            OnNextButton?.Invoke(this, EventArgs.Empty);
        });
    }

    private void Update()
    {
        dayNumberText.text = GameManager.Instance.GetDay().ToString();
        woodNumberText.text = Resources.Instance.GetWood().ToString();
    }
}
