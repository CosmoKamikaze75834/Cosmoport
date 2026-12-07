using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeBoosterView : MonoBehaviour
{
    [SerializeField] private Button _boosterButton;
    [SerializeField] private TMP_Text _boosterCountText;
    [SerializeField] private Image _adIcon;

    public event Action BoosterRequested;

    private void OnEnable()
    {
        _boosterButton.onClick.AddListener(OnBoosterClicked);
    }

    private void OnDisable()
    {
        _boosterButton.onClick.RemoveListener(OnBoosterClicked);
    }

    public void SetBoosterCount(int count)
    {
        bool hasBoosters = count > 0;

        _boosterCountText.text = count.ToString();
        _boosterCountText.gameObject.SetActive(hasBoosters);
        _adIcon.gameObject.SetActive(!hasBoosters);
    }

    private void OnBoosterClicked()
    {
        BoosterRequested?.Invoke();
    }
}