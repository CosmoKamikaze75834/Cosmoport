using System;
using UnityEngine;
using UnityEngine.UI;

public class ZonesWindow : Window
{
    [SerializeField] private Button _currentZoneButton;

    public event Action StationRequested;

    private void OnEnable()
    {
        _currentZoneButton.onClick.AddListener(OnCurrentZoneClicked);
    }

    private void OnDisable()
    {
        _currentZoneButton.onClick.RemoveListener(OnCurrentZoneClicked);
    }

    private void OnCurrentZoneClicked()
    {
        StationRequested?.Invoke();
    }
}