public class LevelSaveDataFinder
{
    private readonly LevelDatabase _database;

    public LevelSaveDataFinder(LevelDatabase database)
    {
        _database = database;
    }

    public LevelData Find(int levelNumber)
    {
        foreach (LevelData level in _database.Levels)
        {
            if (level != null && level.LevelNumber == levelNumber)
                return level;
        }

        return null;
    }
}