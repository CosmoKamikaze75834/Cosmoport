using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Level Generation/Level Database")]

public class LevelDatabase : ScriptableObject
{
    [SerializeField] private List<LevelData> _levels = new List<LevelData>();

    public int LevelCount => _levels.Count;
    public IReadOnlyList<LevelData> Levels => _levels.AsReadOnly();

    public bool RemoveLevel(LevelData levelData)
    {
        return _levels.Remove(levelData);
    }

    public bool AddLevel(LevelData levelData)
    {
        if (levelData == null)
            return false;

        if (_levels.Exists(level => level != null && level.LevelNumber == levelData.LevelNumber))
            return false;

        _levels.Add(levelData);

        return true;
    }
}