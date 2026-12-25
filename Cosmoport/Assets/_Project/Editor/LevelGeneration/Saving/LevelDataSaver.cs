using System;
using System.IO;
using UnityEditor;

public class LevelDataSaver
{
    private const string FolderName = "GeneratedLevels";
    private const int PathStartIndex = 0;
    private const string LevelNumberFormat = "D2";

    private readonly LevelDatabase _database;

    public LevelDataSaver(LevelDatabase database)
    {
        _database = database;
    }

    public void Save(LevelData level)
    {
        ValidateSave(level);
        string path = GetAssetPath(level.LevelNumber);

        if (File.Exists(path) || !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path)))
            throw new IOException($"Путь уже занят: {path}");

        if (_database.AddLevel(level) == false)
            throw new InvalidOperationException($"Уровень {level.LevelNumber} уже есть в базе.");

        try
        {
            AssetDatabase.CreateAsset(level, path);

            if (AssetDatabase.GetAssetPath(level) != path)
                throw new IOException($"Не удалось создать ассет: {path}");

            SaveDatabase();
        }
        catch
        {
            RollbackSave(level, path);
            throw;
        }
    }

    private void ValidateSave(LevelData level)
    {
        if (level == null)
            throw new ArgumentNullException(nameof(level));

        if (_database == null || AssetDatabase.Contains(_database) == false)
            throw new InvalidOperationException("Сначала сохрани базу уровней как ассет.");

        if (AssetDatabase.Contains(level))
            throw new InvalidOperationException("Этот уровень уже сохранён как ассет.");
    }

    private string GetAssetPath(int levelNumber)
    {
        string databasePath = AssetDatabase.GetAssetPath(_database);
        string parent = databasePath.Substring(PathStartIndex, databasePath.LastIndexOf('/'));
        string folder = $"{parent}/{FolderName}";

        if (AssetDatabase.IsValidFolder(folder) == false)
        {
            AssetDatabase.CreateFolder(parent, FolderName);

            if (AssetDatabase.IsValidFolder(folder) == false)
                throw new IOException($"Не удалось создать папку: {folder}");
        }

        return $"{folder}/Level_{levelNumber.ToString(LevelNumberFormat)}.asset";
    }

    private void SaveDatabase()
    {
        EditorUtility.SetDirty(_database);
        AssetDatabase.SaveAssetIfDirty(_database);

        if (EditorUtility.IsDirty(_database))
            throw new IOException("Не удалось сохранить базу уровней.");
    }

    private void RollbackSave(LevelData level, string path)
    {
        _database.RemoveLevel(level);

        if (AssetDatabase.GetAssetPath(level) == path && AssetDatabase.DeleteAsset(path) == false)
            UnityEngine.Debug.LogError($"Не удалось убрать незавершённый ассет: {path}");
    }
}