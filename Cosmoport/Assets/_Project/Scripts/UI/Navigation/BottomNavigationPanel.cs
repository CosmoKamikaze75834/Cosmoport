using System;
using UnityEngine;
using UnityEngine.UI;

public class BottomNavigationPanel : MonoBehaviour
{
    [SerializeField] private Button _zonesButton;
    [SerializeField] private Button _homeButton;
    [SerializeField] private Button _leaderboardButton;

    public event Action ZonesRequested;
    public event Action HomeRequested;
    public event Action LeaderboardRequested;

    private void OnEnable()
    {
        _zonesButton.onClick.AddListener(OnZonesClicked);
        _homeButton.onClick.AddListener(OnHomeClicked);
        _leaderboardButton.onClick.AddListener(OnLeaderboardClicked);
    }

    private void OnDisable()
    {
        _zonesButton.onClick.RemoveListener(OnZonesClicked);
        _homeButton.onClick.RemoveListener(OnHomeClicked);
        _leaderboardButton.onClick.RemoveListener(OnLeaderboardClicked);
    }

    private void OnZonesClicked()
    {
        ZonesRequested?.Invoke();
    }

    private void OnHomeClicked()
    {
        HomeRequested?.Invoke();
    }

    private void OnLeaderboardClicked()
    {
        LeaderboardRequested?.Invoke();
    }
}