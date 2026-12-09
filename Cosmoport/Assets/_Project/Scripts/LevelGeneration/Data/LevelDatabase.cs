using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Level Generation/Level Database")]

public class LevelDatabase : ScriptableObject
{
    [SerializeField] private List<LevelData> _levels = new List<LevelData>();

    public int LevelCount => _levels.Count;

    public bool TryGetLevel(int levelNumber, out LevelData levelData)
    {
        foreach (LevelData level in _levels)
        {
            if (level != null && level.LevelNumber == levelNumber)
            {
                levelData = level;
                return true;
            }
        }

        levelData = null;
        return false;
    }

    public bool AddLevel(LevelData levelData)
    {
        if (levelData == null)
            return false;

        if (TryGetLevel(levelData.LevelNumber, out _))
            return false;

        _levels.Add(levelData);

        return true;
    }
}