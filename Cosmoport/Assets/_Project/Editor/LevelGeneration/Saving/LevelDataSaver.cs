using System;
using System.IO;
using UnityEditor;

public class LevelDataSaver
{
    private const string FolderName = "GeneratedLevels";

    private readonly LevelDatabase _database;

    public LevelDataSaver(LevelDatabase database)
    {
        _database = database;
    }

    public void Save(LevelData level)
    {
        if (level == null)
            throw new ArgumentNullException(nameof(level));

        if (_database == null || !AssetDatabase.Contains(_database))
            throw new InvalidOperationException("Сначала сохрани базу уровней как ассет.");

        if (AssetDatabase.Contains(level))
            throw new InvalidOperationException("Этот уровень уже сохранён как ассет.");

        string path = GetAssetPath(level.LevelNumber);

        if (File.Exists(path) || !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path)))
            throw new IOException($"Путь уже занят: {path}");

        if (!_database.AddLevel(level))
            throw new InvalidOperationException($"Уровень {level.LevelNumber} уже есть в базе.");

        try
        {
            AssetDatabase.CreateAsset(level, path);

            if (AssetDatabase.GetAssetPath(level) != path)
                throw new IOException($"Не удалось создать ассет: {path}");

            EditorUtility.SetDirty(_database);
            AssetDatabase.SaveAssetIfDirty(_database);

            if (EditorUtility.IsDirty(_database))
                throw new IOException("Не удалось сохранить базу уровней.");
        }
        catch
        {
            _database.RemoveLevel(level);

            if (AssetDatabase.GetAssetPath(level) == path && !AssetDatabase.DeleteAsset(path))
                UnityEngine.Debug.LogError($"Не удалось убрать незавершённый ассет: {path}");

            throw;
        }
    }

    private string GetAssetPath(int levelNumber)
    {
        string databasePath = AssetDatabase.GetAssetPath(_database);
        string parent = databasePath.Substring(0, databasePath.LastIndexOf('/'));
        string folder = $"{parent}/{FolderName}";

        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder(parent, FolderName);

            if (!AssetDatabase.IsValidFolder(folder))
                throw new IOException($"Не удалось создать папку: {folder}");
        }

        return $"{folder}/Level_{levelNumber:D2}.asset";
    }
}