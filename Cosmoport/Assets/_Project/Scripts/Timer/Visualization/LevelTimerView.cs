using TMPro;
using UnityEngine;

public class LevelTimerView : MonoBehaviour
{
    [SerializeField] private TMP_Text _timeText;

    public void SetTime(string time)
    {
        _timeText.text = time;
    }
}